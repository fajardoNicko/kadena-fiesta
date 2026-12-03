# Kadena Fiesta — the doubly linked list

Every presentation (the Original and each Revised copy) is a `SlideList`, which is a hand-written doubly linked list of `SlideNode`s. The list is what the app runs on. Previous/Next, the "Slide N of M" counter, the filmstrip, insert/delete/reorder, Present mode and saving all walk or relink these nodes. SQLite only stores the chain between runs.

Files:
- `src/KadenaFiesta/Structures/SlideNode.cs`
- `src/KadenaFiesta/Structures/SlideList.cs`
- `src/KadenaFiesta/Structures/SnapshotStack.cs` (undo/redo, a singly linked stack)
- `src/KadenaFiesta/Data/SlideStore.cs` (list ⇄ SQLite rows)

## Layout

```mermaid
flowchart LR
    H((Head)) --> A
    A["Node 1<br/>Data: Title slide"] -- Next --> B["Node 2<br/>Data: Where and when"]
    B -- Prev --> A
    B -- Next --> C["Node 3<br/>Data: The giant parols"]
    C -- Prev --> B
    C -- Next --> D["Node 4<br/>Data: Why it matters"]
    D -- Prev --> C
    T((Tail)) --> D
```

```
 Head                                              Tail
  |                                                  |
  v                                                  v
 [null|Title|*]<->[*|Where|*]<->[*|Parols|*]<->[*|Why|null]        Count = 4
   Prev Data Next
```

- `SlideNode` has `Data` (a `Slide` holding title, body text, image path and layout), `Next` and `Prev`. The setters are `internal`, so only `SlideList` can relink nodes. Each node also remembers its owning list (`Owner`), so a node from another list, or one that was already removed, is rejected with `ArgumentException`.
- `SlideList` keeps `Head`, `Tail` and `Count`.

## Operations

| Operation | Method | Complexity | What happens to the pointers |
|---|---|---|---|
| Add at start | `SlideList.AddFirst(Slide)` | O(1) | `new.Next = Head; Head.Prev = new; Head = new` (on an empty list Head = Tail = new) |
| Add at end | `SlideList.AddLast(Slide)` | O(1) | `new.Prev = Tail; Tail.Next = new; Tail = new` |
| Insert after selected | `SlideList.InsertAfter(node, Slide)` | O(1) | `new.Prev = node; new.Next = node.Next; node.Next.Prev = new; node.Next = new` (after Tail, it calls `AddLast`) |
| Insert before | `SlideList.InsertBefore(node, Slide)` | O(1) | `InsertAfter(node.Prev)`, or `AddFirst` at the head |
| Delete | `SlideList.Remove(node)` | O(1) | `node.Prev.Next = node.Next` (or `Head = node.Next`); `node.Next.Prev = node.Prev` (or `Tail = node.Prev`); `Count--`; the removed node is detached |
| Edit | `SlideList.Edit(node, Slide)` | O(1) | Copies the new title, text, image and layout into `node.Data`. The pointers do not change. |
| Move left | `SlideList.MoveLeft(node)` | O(1) | Swaps the node with its `Prev` by relinking four pointers (`before`, `left`, `node`, `after`) and fixes Head/Tail |
| Move right | `SlideList.MoveRight(node)` | O(1) | `MoveLeft(node.Next)` |
| Traverse forward | `SlideList.TraverseForward()` | O(n) | From `Head`, following `Next` |
| Traverse backward | `SlideList.TraverseBackward()` | O(n) | From `Tail`, following `Prev` |
| Find by position | `SlideList.NodeAt(i)` | O(n/2) | Walks from Head if `i` is in the first half, otherwise from Tail using `Prev` |
| Position of node | `SlideList.IndexOf(node)` | O(n) | Walks from Head |
| Deep copy | `SlideList.DeepCopy()` | O(n) | Builds a new list. For each node it calls `AddLast(cur.Data.Clone())`, so it creates new nodes **and** new `Slide` objects. |
| Integrity check | `SlideList.FindIntegrityProblem()` | O(n) | Confirms `Head.Prev == null`, `Tail.Next == null`, `node.Next.Prev == node` for every node, that the walk ends at Tail, and that the walk length equals `Count` (which also catches cycles) |

Finding the selected node is O(n) because the browser sends a 1-based position (`?s=3`). After that, the change itself is O(1).

### Why DeepCopy matters
If Revised reused the Original's nodes, or even its `Slide` objects, editing a revised slide would change the Original too. `DeepCopy` builds brand-new nodes holding `Slide.Clone()` copies. The tests check this both ways. Every node and every `Data` object in the copy is a different reference (`Assert.NotSame`). After the copy is edited, has slides deleted, is reordered and is saved, the Original's titles and text still match a snapshot taken beforehand, and its node references are unchanged (`SlideListTests`, `RevisionEditorTests`, `RoleTests`).

## Where the list is used

| Feature | Code |
|---|---|
| Original deck per topic | `PresentationService._originals` keeps one `Deck { Info, Slides }` per topic in memory |
| Create revised copy | `RevisionEditor.StartFromOriginal`, which calls `PresentationService.CopyOriginal` (`DeepCopy`) |
| Revised add/edit/delete/move | `RevisionEditor.Add/Edit/Delete/Move` call `AddFirst`/`InsertAfter`/`AddLast`/`Edit`/`Remove`/`MoveLeft`/`MoveRight` on the working list |
| Working copy storage | `WorkspaceStore`, an in-memory dictionary keyed by `userId:topicId` and holding a `RevisionWorkspace` |
| Reset to Original | `RevisionEditor.ResetToOriginal` replaces the working list with a fresh `DeepCopy` of the Original |
| Undo / Redo | Before each change, `RevisionEditor.Mutate` pushes `Slides.DeepCopy()` onto `Undo` (a `SnapshotStack`) and clears `Redo`. `UndoLast`/`RedoLast` move whole lists between the two stacks. |
| Admin edits to Original | `PresentationService.MutateOriginal` deep-copies the Original, applies the change, saves it, then swaps the in-memory deck |
| Counter, filmstrip, Prev/Next | `SlideList.Nodes()` and `Count`. The view links to the neighbours of the selected node. |
| Present mode | `SlideList.TraverseForward()` produces the slides in order |

## How the list interacts with SQLite

**Load at start.** `PresentationService.Load()` reads categories and topics, then calls `SlideStore.Read` for every ORIGINAL presentation. `Read`:
1. loads all slide rows for the presentation into a dictionary keyed by `slide_id`;
2. finds the single row whose `prev_slide_id IS NULL` (the Head);
3. follows `next_slide_id` from row to row and calls `AddLast` for each one, checking that every row's `prev_slide_id` points back to the row before it and that its `position` matches its place in the chain;
4. fails with `InvalidDataException` if there are two heads, no head, a broken back-pointer, a position gap, a cycle, or rows that the chain never reaches.

Saved revised versions are rebuilt the same way when they are opened (`LoadPresentation`).

**Write-through on change.** `SlideStore.Write` runs inside one transaction:
1. it deletes the presentation's old slide rows;
2. it walks the list from `Head` and inserts each slide with `position` = 1, 2, 3, …;
3. it fills in `prev_slide_id`/`next_slide_id` from the ids it just inserted, so the rows mirror the `Prev`/`Next` pointers (the test `Slide_rows_mirror_the_node_pointers` checks this).

- **Admin edits:** every Original change is written right away in the same transaction that updates the presentation row. The in-memory list is replaced only after the commit succeeds.
- **Revised:** edits stay in memory until **Save revision**. `SaveRevision` deep-copies the working list, inserts a new `presentations` row (`REVISED`, next `version_no` for that user and topic, `saved_at`, `based_on_presentation_id`) and writes the copy's slides in the same transaction. The working list is never written into an existing version.

## Walkthrough (matches the smoke test)

The Original for Giant Lantern Festival is `Head → [Title] ⇄ [Where] ⇄ [Parols] ⇄ [Why] ← Tail`, Count 4.

1. **Create revised copy**: `DeepCopy` builds 4 new nodes. The Original and Revised share nothing.
2. **Add at start** "Magandang gabi!": `AddFirst` gives `[Magandang] ⇄ [Title] ⇄ [Where] ⇄ [Parols] ⇄ [Why]`, Count 5.
3. **Add after slide 3** "Parol making": `InsertAfter(node 3)` links it between Where and Parols, Count 6.
4. **Add at end** "Salamat po!": `AddLast`, Count 7.
5. **Edit slide 3**: `Edit` changes Where's data to "When and where to go". No pointers change.
6. **Move slide 4 left**, then back **right**: `MoveLeft`/`MoveRight` swap neighbours by relinking.
7. **Delete slide 6** ("Why it matters"): `Remove` joins Parols ⇄ Salamat, Count 6.
8. **Undo** puts the earlier snapshot back (Count 7), and **Redo** applies the delete again.
9. **Save revision** writes 6 rows with positions 1–6 and prev/next ids. This is `Revised v1`.
10. Opening the Original still shows the 4 original slides.
11. After a restart, `Revised v1` is rebuilt by following `next_slide_id` from its head row, and the slides come back in the same order.
