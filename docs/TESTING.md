# Kadena Fiesta: testing results (2026-12-03)

## Automated tests (`dotnet test`)

**61 passed, 0 failed.** Persistence, editor and role tests each use a fresh temporary SQLite file. A "restart" means building a new `PresentationService` over the same file.

| Class | Tests | Covers |
|---|---|---|
| `SlideListTests` | 25 | Forward and backward traversal; AddFirst (including on an empty list); InsertAfter in the middle and at the tail; AddLast; InsertBefore; Remove at the start, middle, end and on a single-node list; rejecting removed or foreign nodes; Edit keeps pointers; MoveLeft/MoveRight (including 1- and 2-node lists); NodeAt/IndexOf; DeepCopy gives new nodes and new data objects; editing, deleting and reordering the copy never changes the original (and the reverse); Clear; 400 random mixed operations checked against a mirror list |
| `PersistenceTests` | 10 | Seed of 8 categories and 42 topics with exact Appendix A fields; seeded Originals rebuilt with consistent pointers; slide rows mirror Prev/Next; revised versions persist after restart while the Original stays unchanged; saving does not alias the working list; per-user and per-topic version numbers; empty or invalid decks rejected; corrupted prev pointer detected on load; BCrypt accounts and registration validation; idempotent seeding |
| `RevisionEditorTests` | 8 | Working copy shares no nodes with the Original; Original unchanged after add, edit, delete, move and save (also after restart); edits after a save don't change the saved version; Reset to Original; deleting every slide; invalid edits leave the chain untouched; workspaces separated by user and topic; opening a saved version is owner-only |
| `RoleTests` | 4 | **USER cannot create, add, edit, delete or move Original slides (service-level `RoleException`)**; admin authoring persists after restart; admin edits don't affect existing revisions or working copies; the Original keeps at least one slide |
| `SnapshotStackTests` | 2 | LIFO Push/Pop/Peek, errors when empty, capacity drops the oldest entry |
| `UndoRedoTests` | 3 | Undo/redo restore deep-copied snapshots; snapshots don't alias the live list; Reset can be undone |
| `FiestackImporterTests` | 4 | Import from a `festivals` table; loose name match with missing columns; fallback when the file, table or row is missing or the file is not a database; default path resolution |

Full list of test names:

```
SlideListTests: Empty_list_has_no_head_tail_and_zero_count, Forward_and_backward_traversal_follow_next_and_prev,
  AddFirst_inserts_at_the_beginning, AddFirst_on_empty_list_sets_head_and_tail, InsertAfter_middle_node_fixes_both_neighbours,
  InsertAfter_tail_appends_and_moves_tail, AddLast_inserts_at_the_end, InsertBefore_head_and_middle, Remove_beginning_moves_head,
  Remove_middle_joins_neighbours, Remove_end_moves_tail, Remove_only_node_empties_list, Removed_node_cannot_be_used_again,
  Nodes_from_another_list_are_rejected, Edit_changes_data_but_not_pointers, MoveLeft_and_MoveRight_relink_pointers,
  Move_in_two_node_list_swaps_head_and_tail, Move_on_single_node_is_a_no_op, NodeAt_and_IndexOf_walk_from_either_end,
  DeepCopy_creates_new_nodes_and_new_slide_objects, Editing_deleting_reordering_copy_never_changes_original,
  Editing_original_never_changes_an_existing_copy, DeepCopy_of_empty_list_is_empty_and_independent, Clear_detaches_every_node,
  Long_sequence_of_mixed_operations_keeps_pointers_consistent
PersistenceTests: Seed_creates_8_categories_and_42_appendix_topics, Seeded_originals_are_rebuilt_as_linked_lists_with_consistent_pointers,
  Slide_rows_mirror_the_node_pointers, Revised_versions_persist_after_restart_and_original_is_unchanged, Saving_does_not_alias_the_working_list,
  Versions_are_numbered_per_user_and_topic, Empty_or_invalid_decks_are_rejected, Broken_pointer_rows_are_detected_on_load,
  Seeded_accounts_use_bcrypt_and_registration_validates, EnsureCreated_twice_does_not_duplicate_seed
RevisionEditorTests: Working_copy_shares_no_nodes_or_slides_with_the_original, Original_unchanged_after_revised_add_edit_delete_move_and_save,
  Edits_after_saving_do_not_change_the_saved_version, Reset_to_original_rebuilds_a_fresh_deep_copy,
  Deleting_every_slide_leaves_an_empty_chain_that_cannot_be_saved, Invalid_edits_are_rejected_without_changing_the_chain,
  Workspaces_are_separate_per_user_and_topic, Opening_a_saved_version_copies_it_and_only_the_owner_may_open_it
RoleTests: User_role_cannot_modify_the_original_at_service_level, Admin_authors_an_original_and_it_persists_after_restart,
  Admin_editing_original_never_changes_existing_revisions_or_working_copies, Original_must_keep_at_least_one_slide
SnapshotStackTests: Push_pop_peek_follow_lifo_order, Capacity_drops_the_oldest_snapshot
UndoRedoTests: Undo_and_redo_restore_deep_copied_snapshots, Snapshots_do_not_alias_the_live_list, Reset_to_original_can_be_undone
FiestackImporterTests: Imports_summary_from_fiestack_festivals_table, Matches_names_loosely_and_tolerates_missing_columns,
  Falls_back_to_topic_fields_when_database_is_missing_or_unusable, Default_path_points_next_to_the_fiestack_app
```

## HTTP smoke test (real app on port 5103)

`smoke_kadena.py` ran against the running app on a fresh database (phase 1). The app was then stopped and started again on the same database file (phase 2). **57 checks passed (50 + 7).**

Phase 1:
- The home page shows 8 categories, 42 topics and 42 Original decks, each built from the Fiestack summary data and pending verification.
- The Original viewer shows "Slide 1 of 4", is read-only and carries the verification note. The filmstrip order is correct, `?s=` navigation works, Previous/Next point to the neighbours, and an out-of-range position clamps to the tail.
- No linked-list internals appear on the workspace. The How it works page shows the chain inside a details element.
- Present mode renders the traversed slides.
- A topic without an Original shows the empty state. An unknown topic returns 404.
- Anonymous revised actions redirect to sign in. A wrong password is rejected. A POST without an antiforgery token returns 400.
- Revised copy: create; add at start, after the selected slide and at the end; blank title rejected; edit; move left and right; the head can't move further left; delete.
- Undo, redo, Import from Fiestack (the Fiestack database was not present, so the slide used the topic fields and the message said so), Present for the working copy, and undo of the import.
- The ORIGINAL is unchanged while the revised copy has unsaved edits.
- Save creates Revised v1 and then v2, with the versions listed. Reset to Original works. The saved-version viewer and the My revisions page work.
- A USER posting to the admin Original editor gets the 403 page, and the Original stays intact.
- Self-registration works, a duplicate username is rejected, and another user gets 403 on my saved version.
- Admin: create an Original for a topic whose Original was removed (every topic ships with one); add, edit, move and delete its slides; edit an existing Original. The edit is visible to users, and the saved revision is unaffected.

Phase 2 (after restart):
- Revised v1 and v2 persisted, and the unsaved working copy is gone.
- v1's 6-slide chain is rebuilt in order, and v2 is rebuilt too.
- The admin-authored Original and the admin's edit persisted.
- Opening v1 in the editor and saving it creates Revised v3.

Screenshots in `docs/screenshots/` were captured with headless Edge from the same smoke database.
