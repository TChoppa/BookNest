# BookNest Project Estimation and Delivery Flow

**Prepared:** 27 November 2026  
**Planned duration:** 6 weeks (approximately 1.5 months)

## Project summary

BookNest is a role-based library and student collaboration web application. The original delivery estimate was organized into six one-week phases. The first four phases are complete. The buy-and-sell freelance marketplace has not started, and final polishing and client installation remain.

| Phase | Scope | Estimate | Status |
|---|---|---:|---|
| 1 | Design and book/category section | 1 week | Complete |
| 2 | Orders, cart, and dashboard | 1 week | Complete |
| 3 | ClubHost | 1 week | Complete |
| 4 | Waitlist and notifications | 1 week | Complete |
| 5 | Freelance marketplace: buying and selling | 1 week | Not started; start when agreed with the client |
| 6 | Polishing, final checks, and client installation | 1 week | Pending |
| **Total** |  | **6 weeks** | **Four phases complete; two phases pending** |

The remaining estimate is approximately two weeks if the marketplace is included in the agreed scope and the client environment and feedback are available on time. If the marketplace is deferred, the final polishing and installation phase can be planned separately. Dates should be agreed after confirming the marketplace requirements and installation environment.

## Completed application flow

### 1. Account, design, and book discovery

1. A user registers or signs in.
2. The interface provides role-aware navigation and dashboard content.
3. Students browse the book and category areas to find titles and check availability.

### 2. Cart, orders, and library fulfilment

1. A student adds available books to the cart and adjusts quantities as needed.
2. The student confirms the order and receives an order reference.
3. The student can review their order status and history.
4. A librarian reviews and updates order fulfilment, records book issue and return, and handles overdue items and applicable fines.
5. The dashboard presents relevant cart, order, and overdue summaries according to the user's role.

### 3. ClubHost collaboration

1. A host creates a ClubHost room.
2. Students browse available rooms and join a room.
3. Room participants can share attachments through the room workflow.
4. The dashboard summarizes room status, including ongoing, upcoming, and expired rooms.

### 4. FIFO book waitlist and notifications

1. When a book is unavailable, a student can join its waitlist.
2. Students are offered copies in first-come, first-served order when stock becomes available.
3. The selected student receives an in-app availability notification and can accept the offer.
4. The offer is held for a configured period. If it expires or is cancelled, the reservation is released and the next waiting student can receive the offer.
5. A librarian records physical collection. The collected book is recorded through the normal order workflow.
6. Students can view or cancel eligible waitlist entries.

## Pending work

### Phase 5 — Buy-and-sell freelance marketplace (estimated 1 week)

This feature has not started. The estimate is provisional until the client confirms the desired buyer and seller journeys, listing details, communication or order process, and any payment or moderation requirements. Payment handling is not assumed to be included unless explicitly agreed.

### Phase 6 — Polishing and client installation (estimated 1 week)

Planned activities:

- Run client acceptance checks across the agreed user roles and workflows.
- Address defects and agreed usability or responsive-layout polish.
- Prepare application configuration and database setup for the client environment.
- Install/deploy the agreed build and verify that the application starts and its main flows work.
- Provide a handover covering access, basic operation, and known scope boundaries.

The installation estimate assumes the client provides the required hosting or server access, database details, and configuration decisions. Delays in access, feedback, or changes to agreed scope may affect the schedule.

## Technology overview

- **Application:** ASP.NET Core MVC on .NET 8
- **Backend:** C# with service and repository layers
- **Data access and database:** Entity Framework Core 8 and Microsoft SQL Server
- **User interface:** Razor views, HTML, CSS, Bootstrap, and JavaScript
- **Authentication:** Cookie-based sign-in with role-based access

## Scope and schedule assumptions

- The estimates are phase-level development estimates, not fixed calendar dates.
- Each phase assumes timely review and acceptance of its deliverables.
- The freelance marketplace remains outside completed scope until its implementation and acceptance are finished.
- Final installation depends on the target environment being available and compatible with the application configuration.
- Any new requirements discovered during client review should be assessed for schedule impact before being added.
