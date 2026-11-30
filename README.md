# Navneet Singh — Vintage Travel Website

A vintage travel-journal website for **Navneet Singh**, a personal guide for international travellers
across India, Nepal, Bhutan and Ladakh. Built from `Navneet_Singh_Vintage_Travel_Website_Prompt.pdf`.

| Layer | Tech |
|---|---|
| Frontend | React 19 + TypeScript + Vite, React Router 7 (`frontend/`) |
| Backend | ASP.NET Core 10 Web API, C# (`backend/`) |
| Database | PostgreSQL 18 (pgAdmin 4), database **`Vintage`**, EF Core 10 + Npgsql (`database/`) |
| Auth | ASP.NET Core Identity (hashed passwords, lockout) + JWT with security-stamp revocation |

## Project structure

```
backend/
  Vintage.sln
  src/Vintage.Domain/          Entities, enums (no dependencies)
  src/Vintage.Application/     DTOs, validation, services, interfaces (IAppDbContext, IEmailSender, IFileStorage)
  src/Vintage.Infrastructure/  AppDbContext, EF config + migrations, Identity, SMTP email, local file storage, seeder
  src/Vintage.Api/             Controllers (public + /api/admin/*), auth, exception handling, CORS, rate limiting
database/
  01_schema.sql                Idempotent CREATE TABLE script (generated from migrations)
  02_demo_seed.sql             Demo content (no users)
  README.md                    ER diagram + pgAdmin instructions
frontend/
  src/api/                     Central API client + types
  src/components/              Header, Footer, VintageHero, DestinationCard, TourCard, TestimonialCard,
                               EnquiryForm, JournalCard, Breadcrumbs, LoadingState/ErrorState, ImageFrame, Seo
  src/pages/                   Public pages
  src/admin/                   AdminLayout, dashboard, enquiries, generic CRUD editor, settings (lazy-loaded)
  src/styles/global.css        Vintage design system (tokens, components)
```

## Running locally

Prerequisites: .NET 10 SDK, Node 22+, PostgreSQL 18 running on `localhost:5432`.

### 1. Secrets (once) — stored in .NET user-secrets, never in the repo

```powershell
cd backend/src/Vintage.Api
dotnet user-secrets set "ConnectionStrings:Vintage" "Host=localhost;Port=5432;Database=Vintage;Username=postgres;Password=<your password>"
dotnet user-secrets set "Jwt:SigningKey" "<random string of 32+ characters>"
dotnet user-secrets set "SeedAdmin:Email" "admin@vintage.local"
dotnet user-secrets set "SeedAdmin:Password" "<Strong!Password123>"
dotnet user-secrets list     # to see the current values
```

### 2. API → http://localhost:5036

```powershell
cd backend/src/Vintage.Api
dotnet run --launch-profile http
```

In Development the API applies migrations to the `Vintage` database, then seeds roles, the admin user,
editable settings and pages, and **demo content** (only if no destinations exist).
API docs: http://localhost:5036/scalar/v1 · OpenAPI: `/openapi/v1.json` · sitemap: `/sitemap.xml`

### 3. Website

```powershell
cd frontend
npm install
npm run dev            # http://localhost:5173  (use: npm run dev -- --port 5174 if 5173 is taken)
```

Admin: http://localhost:5173/admin (sign in with the SeedAdmin credentials).

Frontend config is in `frontend/.env.development` (`VITE_API_BASE_URL`, `VITE_SITE_URL`).
Allowed browser origins are in `appsettings.Development.json → Cors:AllowedOrigins`.

## Features

**Public site:** Home (hero, intro, philosophy, featured destinations/journeys, approved reviews, contact),
About, Destinations + detail (overview, best time, highlights, culture, notes, gallery, FAQs, enquiry),
Journeys with category/destination filters + detail (day-by-day itinerary, included/excluded, accommodation,
activity level, price or "on request", availability), Custom Trip Planner, Travel Journal/Gallery,
Guest Reviews, Travel Information blog (categories, search, pagination, slug URLs), Contact, FAQ, Privacy, Terms.

**Enquiries:** validated client- and server-side, consent required, honeypot + rate limit (5 per 10 min per IP in
production), unique reference `NS-YYMM-XXXXX`, saved to PostgreSQL, wording makes clear it is **not a booking**.
Optional acknowledgement + admin email via SMTP (`Email:*` settings; failures are logged and never lose the enquiry).

**Admin:** dashboard, enquiries (filter by status/date/search, status workflow New → Contacted → Planning →
Quoted → Won/Closed, follow-up date, internal notes, delete for privacy requests), CRUD for destinations, tours
(with itinerary editor), categories, gallery/journal, blog, FAQs, reviews (publishing requires "verified genuine";
enforced by the API **and** a DB check constraint), pages/policies, and site settings (contact details, socials,
languages — empty values are hidden publicly). Draft/Published states, timestamps, image upload
(JPG/PNG/WebP, 5 MB, content signature checked, random file names). Roles: **Admin** (everything) and
**Editor** (content only).

**Security:** Identity password hashing + lockout, JWT (2 h) revoked on logout/password change, role policies on
every admin endpoint, RFC 7807 errors without stack traces, structured logging, CORS allow-list, rate limiting on
enquiries and login, `nosniff`/`DENY` frame headers, HTTPS + HSTS outside Development, no HTML rendered from the
database (owner text uses a safe mini-markup: `## heading`, `- list`, blank line = paragraph).

**SEO and accessibility:** per-page title, description, canonical and Open Graph tags, JSON-LD (TravelAgency,
TouristTrip, Article, FAQPage, Breadcrumbs), `sitemap.xml` built from published content, `robots.txt`, a skip
link, semantic landmarks, visible focus, labelled form fields with error messages linked to their inputs,
reduced-motion support, and self-hosted fonts (no third-party requests).

## Before launch — owner content checklist

The site does **not** invent personal or business facts. Replace or confirm in Admin:

- [ ] Settings: business email, phone/WhatsApp, social links, languages spoken, verified experience, licences, address (optional)
- [ ] About page story; Privacy, Terms and **cancellation policy** (marked "Needs owner review")
- [ ] Demo destinations and journeys (marked DEMO), with practical details verified, then untick "needs verification"
- [ ] Real, licensed photographs with alt text (illustrated placeholders show until then)
- [ ] Genuine guest reviews only (delete the EXAMPLE entry)
- [ ] Clear the "Preview site" notice (Settings → Site-wide notice)
- [ ] Set `Site:PublicUrl` and the domain in `frontend/public/robots.txt`

## Free deployment on Render.com (one click, from this repo)

`render.yaml` defines everything: a free PostgreSQL database, the API (Docker, `backend/Dockerfile`) and the
React site (static). No credit card is needed for the free plan.

1. Sign in at https://render.com with **GitHub** and allow access to this repository.
2. **New → Blueprint →** select the `vintage` repository → Render reads `render.yaml`.
3. Fill the two values it asks for: `SeedAdmin__Email` and `SeedAdmin__Password`
   (min 10 characters with an upper-case letter, a number and a symbol). Click **Apply**.
4. Wait for the first build (about 5-10 min). The site URL is shown on the `navneet-vintage-web` service, e.g.
   `https://navneet-vintage-web.onrender.com`; the admin is at `/admin`.

Migrations, demo content and the admin user are created automatically on first start.
Every `git push` to `main` redeploys.

**Free-plan limits:** the API sleeps after 15 minutes without visitors (the first request then takes about a minute);
the free database **expires after 30 days** (upgrade it, or point `ConnectionStrings__Vintage` at a free
[Neon](https://neon.tech) database — URL-style connection strings are supported); uploaded images are stored on the
container's disk and are **lost on each redeploy** (use object storage for production).

## Production deployment (summary)

- **Database:** managed PostgreSQL (Azure Database for PostgreSQL, AWS RDS, or a VPS). Apply `01_schema.sql` or run
  migrations from CI; set `Database:MigrateOnStartup=false`; schedule `pg_dump -Fc` backups and test restores.
- **API:** Azure App Service / container / Linux VPS behind Nginx. Supply secrets as environment variables
  (`ConnectionStrings__Vintage`, `Jwt__SigningKey`, `Email__Password`…), set `Cors__AllowedOrigins__0=https://yourdomain`,
  `Site__PublicUrl`. Move uploads to object storage (implement `IFileStorage`) or a persistent volume.
- **Frontend:** `npm run build` → deploy `dist/` to Netlify, Vercel, Azure Static Web Apps or Nginx, with SPA
  fallback to `index.html`. Set `VITE_API_BASE_URL` at build time.
- **Domain/HTTPS:** DNS A/CNAME records for `www` and `api`, TLS certificates (Let's Encrypt or the platform's),
  then proxy `/sitemap.xml` to the API.
- **Monitoring:** platform logs or Application Insights, uptime checks on `/health`.

## Known limitations / next phases

- Bookings, deposits and payments are intentionally **out of scope** (enquiry-only, per the brief).
- Password reset and enquiry emails need SMTP configured; without it they are logged and skipped.
- There is no admin user-management screen yet. Create Editors with `UserManager`, or extend the seeder.
- The SPA renders meta tags client-side. For best SEO, add pre-rendering or SSR later.
- No automated test project yet. The API was verified with an end-to-end script (see below).
