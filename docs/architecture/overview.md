# Architecture overview

| Area | Responsibility | Change guidance |
| --- | --- | --- |
| `source/Core.cs`, `Hw` | Reads parts from Windows | A reader that fails must be recorded in `Errors`, never treated as a missing part |
| `source/Core.cs`, `Comparer` | Decides Missing, Changed, New, Check, SameModel or Match | Add a case to `tests/Tests.cs` for each rule |
| `source/Core.cs`, `Reports` and `Store` | Reports, saved lists and the record code | Old `.pcparts` files must still open |
| `source/Ui.cs` | The window | Must fit a small screen with large text |
| `installer/PartsProof.iss` | Setup and removal | Keeps saved lists unless the user agrees to delete them |
