# BookNest Project Estimation and Delivery Flow

**Prepared:** 27 November 2026  
**Planned duration:** 6 weeks (approximately 1.5 months)

## Project summary

BookNest is a role-based library and student collaboration web application. The original delivery estimate was organized into six one-week phases. The first five phases are complete, including the student publications marketplace. Final polishing and client installation remain.

| Phase | Scope | Estimate | Status |
|---|---|---:|---|
| 1 | Design and book/category section | 1 week | Complete |
| 2 | Orders, cart, and dashboard | 1 week | Complete |
| 3 | ClubHost | 1 week | Complete |
| 4 | Waitlist and notifications | 1 week | Complete |
| 5 | Student publications marketplace: buying and selling | 1 week | Complete |
| 6 | Polishing, final checks, and client installation | 1 week | Pending |
| **Total** |  | **6 weeks** | **Five phases complete; one phase pending** |

The remaining estimate is approximately one week, provided the client environment and feedback are available on time.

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

### 5. Student publications marketplace

1. A student submits their own book with a title, description, price, cover image, and PDF.
2. A librarian is notified, reviews the PDF, and approves or rejects it with a reason.
3. Students and faculty browse approved books and send a purchase request, paying by cash or UPI outside the application.
4. An administrator confirms the payment, after which the buyer can open the PDF.
5. The application records the commission (10% by default, adjustable by the administrator) and the author's share.
6. The administrator pays the author outside the application and marks the sale settled.

Online payment is not included.

## Pending work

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
- Marketplace payments are handled manually; online payment would be a separate scope item.
- Final installation depends on the target environment being available and compatible with the application configuration.
- Any new requirements discovered during client review should be assessed for schedule impact before being added.
