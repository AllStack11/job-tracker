# Product specification
Personal utility first, portfolio second, commercial potential third. Multi-user SaaS, open-core, self-hostable, installable PWA. Technical professionals are initial audience, not a hardcoded restriction. Core works without AI; BYOK first, managed AI later. Quick capture target under 15 seconds; only company and title required. Export/delete, privacy, reversible automation and accessibility are core requirements.

## Modules and requirements
- Applications: title, description, seniority, employment type, company, location/work arrangement, relocation, compensation min/max/currency/period/equity/benefits, source, URL, applied date, priority, tags, notes, documents, contacts, custom fields, history. Board/table/list/detail, archive, CSV import/export with preview and dedupe.
- Relationships: companies with website/industry/size, contacts with recruiter/hiring manager/referral roles, company history and follow-up. Duplicate warnings, no automatic merge.
- Interviews: independent rounds, recruiter/technical/behavioral/system design/final, date/duration/timezone/link/participants, preparation, questions, feedback, self-assessment, outcome pending/passed/failed/cancelled, follow-up; searchable question library.
- Documents: résumé/cover letter/attachments, immutable associated versions, historical analytics; no full editor.
- Productivity: tasks/reminders linked to application/company/contact/interview or standalone, origin manual/AI/integration/automation; calendar and notifications.
- Analytics: submitted cohorts, response and interview/offer conversion, time to response/offer, stage duration, sources, document performance, goals, compensation, skills. Define qualifying response before implementation; normalize currencies/periods before comparison.
- Integrations: explicit browser capture, Gmail polling, one-way Google Calendar, CSV, outbound webhooks. Inbox shows evidence, diff, confidence and history; approve/edit/dismiss; stale proposals require renewed review.
- Intelligence: optional job/résumé extraction, evidence-based compatibility, preparation, drafts, semantic search and grounded assistant; no hiring probability or invented qualifications.
- Automation: form-based versioned trigger/condition/delay/action rules, templates, execution history, retry/cancel. Trusted user-authored rules may create tasks/reminders; application mutations require review; no auto-send.
- Identity/settings: personal workspace, account/security, connections, AI budgets, preferences, export/deletion.

## UX
Linear/Attio-inspired precision workspace; fixed dashboard counts, response rate, interviews, pending actions, activity, weekly goal, upcoming/overdue/review. Desktop sidebar Overview, Applications, Companies, Contacts, Interviews, Tasks, Calendar, Documents, Analytics, Assistant, Automations, Inbox, Settings. Routes mirror names; application detail /applications/:id, side panel expandable to full page, deep links. Global search and Ctrl/Cmd+K; pinned saved views. Mobile bottom nav Home/Jobs/Tasks/Inbox/More; quick capture, prep and approvals. Table resizable/reorderable/hideable columns, multi-sort, compound filters, inline edits, bulk, grouping, virtualization and persistent preferences. Board/table share data. Saved views store queries, not records. Custom fields text/number/currency/date/bool/single/multi-select/URL/rating. Quick capture URL optional, Saved/Applied, review extraction. Theme system/light/dark, Geist, 4px grid, indigo #4F46E5, violet #8B5CF6, semantic colors, compact/comfortable, 150–250ms motion, reduced motion, WCAG 2.2 AA, keyboard access, no color-only status. Optimistic rollback, skeletons and recovery.

## Exclusions
Mass auto-apply, marketplace, recruiter-facing product, native apps, enterprise teams, live interview assistance, billing, full résumé editor, campaigns, offer comparison, MCP and job snapshots deferred. Outlook, two-way calendar, advanced workflow editor and managed AI later.
