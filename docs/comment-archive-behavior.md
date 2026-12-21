# Comment archive behavior

Archiving marks a comment as retained, read-only thread context. It does not delete the comment, hide its author, erase replies or change the article's archive stage. The comment remains in the same entry's Comments panel with an Archived badge. Its text can no longer be edited. Reply remains a new comment by the replying editor.

Current permissions: the author may archive their own comment; Chief Editor (EC), Deputy Chief Editor (DE) and Super Admin (SV) may also archive another editor's comment as moderation. Ordinary editors cannot archive other people's comments. UI buttons and server checks enforce the same rule. An archive action is recorded in entry history; repeating it does not create duplicate events.

Restore is not exposed in the UI/API. The row and text remain in the database; archiving is not permanent deletion. Adding restore, restricting moderation further, or removing this feature should follow an explicit product decision. The December 21 follow-up asks to agree on that decision after an explanation, so this release does not change the archive permissions or remove the function.

Nothing was sent to Zura by email or WhatsApp. This explanation is recorded for the user's review and may be relayed by them.
