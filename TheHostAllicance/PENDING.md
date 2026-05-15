# TheHostAlliance Pending Work

> **Read this file FIRST at the start of every session.**
> When you finish work, move it from In Progress -> Done. When the user gives you a new task, add it to Pending immediately. Update the Architecture / Flow Index for new features.

Last updated: 2026-05-15

---

## In Progress
- (none — session checkpoint, will continue later)

## Pending — TheHostAlliance / SEdgeOS
### 1. Agent Program rename + Travel Agent page audit
**What's missing:** Rename "Agent System" UI labels -> "Agent Program". Two artifacts (Claude artifact URLs) were truncated when fetched — user wants to confirm spec before deeper work.
**Why:** User wants to position the module as a Travel Agent program for room/unit sales with monthly commission.
**Next steps:** Get the artifact text directly from user. Then audit gaps vs existing pages: AgentSystem.razor, AgentPortal/Dashboard.razor, AgentPayoutReport.razor.

### 2. Tax-Inclusive / Tax-on-top flag per Room Type
**What's missing:** New bool/enum on RoomType to mark price as "tax included" vs "tax added on top". UI in property setup wizard + display in booking pricing.
**Why:** Mentioned in artifact spec.

### 3. CommercePay end-to-end test
**What's missing:** Signature fix shipped (`HmacHexPublic` + `GetSortedJson` once + description field). Needs full guest flow test from TheHostAlliance -> SEdgeOS checkout -> CommercePay staging.
**Why:** Previous run hit "Invalid Signature" error — fix is in but unverified end-to-end.

### 4. Azure Static Web App deployment
**What's missing:** TheHostAlliance built but not deployed. Files in repo: AZURE-DEPLOY.md, deploy-azure.ps1, domain-setup.ps1 (untracked).
**Why:** User has these scripts ready; just needs execution + DNS.

### 5. Switch TheHostAlliance from mock to real API
**What's missing:** `USE_MOCK = true` in Home.razor and Checkout.razor. Flip to false once SEdgeOS API is stable + accessible.

## Done (recent — this session 2026-05-13 to 2026-05-15)
- [x] **MultiCalendar — Master Expand/Collapse + Expense row** — SEdgeOS `2a90c01` — single toolbar button toggles all RoomTypes; rate + OTA markup + expense + units all driven by per-row expand state; legacy `showOtaRateRows` removed
- [x] **Dashboard OTA logo icons** — Today's Activity cards show OTA logo (Airbnb, Booking.com, Agoda, etc.) instead of guest initials; Direct/Marketplace falls back to initial
- [x] **Bookings list UX** — `/bookings` row click opens detail, Action column removed (BookingList + BookingDashboard); `AsSplitQuery + AsNoTracking` for performance
- [x] **Direct Booking form — Unit-first** — Pick Unit auto-fills Room Type; both dropdowns enabled once Property is picked
- [x] **MultiCalendar HA badge** — Marketplace bookings show "HA" badge and indigo color
- [x] **Co-Host gaps closed (1-8)** — ARI block publish on marketplace booking, % only markup, base price floor, application+approval flow, unit picker in invite UI, Pricing tab in CoHostApp, AllianceTransaction on checkout
- [x] **CommercePay signature fix** — refactored to call GetSortedJson once and reuse; HmacHexPublic exposed; description field added; webhook signature verifier helper added
- [x] **TheHostAlliance — page refresh fix** — converted scroll listener from SignalR roundtrip to pure JS with requestAnimationFrame (toggles `body.is-scrolled` CSS class)

## Architecture / Flow Index

### Feature: OTA Landing Page (Blazor Server)
**Entry:** `/` (Home.razor)
**Flow:** Landing page renders with mock data (USE_MOCK=true) OR calls SEdgeOS via MarketplaceApiClient. Pure JS scroll listener toggles `body.is-scrolled` class (no SignalR roundtrip).
**Files:**
- Layout: `Components/Layout/LandingLayout.razor`
- Page: `Components/Pages/Home.razor`
- Service: `Services/MarketplaceApiClient.cs`
- Models: `Models/MarketplaceDtos.cs`, `Models/MockData.cs`
- CSS: `wwwroot/css/landing.css` (uses `body.is-scrolled .ota-nav` selector)
- JS: `wwwroot/js/landing.js` (rAF-throttled pure JS)

### Feature: Marketplace Booking Flow
**Entry:** `/` -> card click -> `/unit/{id}` -> `/checkout/{id}` -> CommercePay -> `/payment-result`
**Flow:** Home.razor card click navigates to UnitDetail. Date picker on unit detail -> Checkout form. Submit calls SEdgeOS `/api/public/marketplace/{publicId}/checkout` with `origin` param -> creates booking + CommercePay payment URL -> redirects to CommercePay -> CommercePay returns to SEdgeOS -> redirects to TheHostAlliance `/payment-result`.
**Files:**
- `Components/Pages/UnitDetail.razor`
- `Components/Pages/Checkout.razor`
- `Components/Pages/PaymentResult.razor`

### Feature: SEdgeOS Marketplace API (Alliance Co-Host Units)
**Entry:** `/api/public/marketplace/*` on SEdgeOS
**Endpoints:** availability, alliance-units, cities, checkout, checkout/return, checkout/callback
**Auth:** `X-THA-Api-Key` header required on all routes except return/callback (browser redirects)
**Files (in SEdgeOS repo):**
- Endpoints: `Endpoints/MarketplaceEndpoints.cs`
- DTOs: inlined at bottom of MarketplaceEndpoints.cs
- CORS: `Program.cs` (MobileApi policy)

---

## Rules for maintaining this file
1. Read at session start.
2. When user asks "is X done?" — check this file, not just git log.
3. When you finish a task: move to Done + add to Architecture Index in the SAME commit.
4. New task from user: add to Pending immediately.
5. "Done" means verified, not just committed.
