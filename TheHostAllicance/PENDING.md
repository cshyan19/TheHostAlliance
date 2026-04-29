# TheHostAlliance Pending Work

> **Read this file FIRST at the start of every session.**
> When you finish work, move it from In Progress -> Done. When the user gives you a new task, add it to Pending immediately. Update the Architecture / Flow Index for new features.

Last updated: 2026-04-28

---

## In Progress
- [ ] **Publish to Azure Web App** — Landing page is built, needs Azure deployment setup

## Pending — TheHostAlliance

## Pending — Other Projects (NOT this branch)

## Done (recent — last 30 days)
- [x] **OTA Landing Page** — Converted React OTA module to Blazor landing page with Inter font, full responsive CSS, scroll-aware nav, category chips, property cards grid, "Why The Alliance" section, footer. Files: `Components/Pages/Home.razor`, `Components/Layout/LandingLayout.razor`, `wwwroot/css/landing.css`, `wwwroot/js/landing.js`

## Architecture / Flow Index

### Feature: OTA Landing Page
**Entry:** `/` (Home.razor)
**Flow:** User visits root URL -> LandingLayout renders (no sidebar) -> Home.razor renders the full OTA landing page with nav, hero search, category chips, property cards, features section, footer. Scroll listener via JS interop toggles nav style.
**Files:**
- Layout: `Components/Layout/LandingLayout.razor`
- Page: `Components/Pages/Home.razor`
- CSS: `wwwroot/css/landing.css`
- JS: `wwwroot/js/landing.js`
- App Shell: `Components/App.razor` (added font + css + js refs)

---

## Rules for maintaining this file
1. Read at session start.
2. When user asks "is X done?" — check this file, not just git log.
3. When you finish a task: move to Done + add to Architecture Index in the SAME commit.
4. New task from user: add to Pending immediately.
5. "Done" means verified, not just committed.
