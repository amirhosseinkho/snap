System Architecture

Overview
- Presentation: Minimal API + Static Frontend (HTML/CSS/JS)
- Application: Services for Auth, Matching, Pricing, Payments
- Infrastructure: EF Core DbContext + Configurations
- Domain: Entities, Enums, Value Objects

Flow
- Rider requests trip -> Pricing estimates -> Matching finds nearest online driver -> Driver accepts -> Trip progresses -> Payment recorded -> Ratings allowed.

Components
- Auth: JWT with role claims (Admin, Rider, Driver).
- Matching: Haversine distance, nearest available driver within a radius.
- Pricing: Base fare + per‑km (+ optional surge).
- Payments: Record payment per trip, update wallets (top-up/payout).
- Admin: CRUD over core entities, list/paginate/filter.

Scalability Considerations
- Use background jobs/queue for dispatch at scale.
- Introduce caching for hot reads (driver locations/active trips).
- Partition trip history by month; indexes on hot queries.

