# Database — PostgreSQL `Vintage`

PostgreSQL 18 (managed with pgAdmin 4). Data access uses **EF Core 10 + Npgsql** with
**snake_case** table/column names (e.g. `tour_itinerary_days.day_number`), so SQL written in
pgAdmin does not need quoted identifiers.

| File | Purpose |
|------|---------|
| `01_schema.sql` | Complete, idempotent `CREATE TABLE` / index / constraint script generated from the EF Core migrations. Safe to run more than once. |
| `02_demo_seed.sql` | *(created after first run)* data-only dump of the seeded **demo** content. |

> The API also creates the schema automatically in Development (`Database:MigrateOnStartup = true`) and
> seeds demo content + the first admin user (`Database:SeedOnStartup = true`). Use **either** the API
> **or** the SQL script — both produce the same schema and record the migration in `__EFMigrationsHistory`.

## ER diagram

```mermaid
erDiagram
    destinations ||--o{ tours : "has (SET NULL)"
    tour_categories ||--o{ tours : "classifies (SET NULL)"
    tours ||--o{ tour_itinerary_days : "has (CASCADE)"
    destinations ||--o{ gallery_items : "photos (SET NULL)"
    tours ||--o{ gallery_items : "photos (SET NULL)"
    destinations ||--o{ faqs : "destination FAQs (SET NULL)"
    destinations ||--o{ enquiries : "about (SET NULL)"
    tours ||--o{ enquiries : "about (SET NULL)"
    enquiries ||--o{ enquiry_notes : "has (CASCADE)"
    blog_categories ||--o{ blog_posts : "groups (SET NULL)"
    asp_net_users ||--o{ asp_net_user_roles : ""
    asp_net_roles ||--o{ asp_net_user_roles : ""

    destinations {
        int id PK
        varchar name
        varchar slug UK
        varchar country
        text overview
        text_array highlights
        bool needs_verification
        varchar hero_image_url
        varchar status "Draft|Published"
        timestamptz created_at
        timestamptz updated_at
    }
    tours {
        int id PK
        varchar slug UK
        varchar title
        int duration_days "CHECK 1-365"
        text_array highlights
        text_array included
        text_array excluded
        varchar activity_level
        numeric price_from "NULL = on request"
        varchar availability
        varchar status
        int destination_id FK
        int category_id FK
    }
    tour_itinerary_days {
        int id PK
        int tour_id FK
        int day_number "UNIQUE(tour_id, day_number)"
        varchar title
    }
    tour_categories { int id PK  varchar slug UK  varchar name }
    gallery_items {
        int id PK
        varchar image_url
        varchar alt_text
        varchar theme
        int destination_id FK
        int tour_id FK
        bool is_published
    }
    enquiries {
        int id PK
        varchar reference UK "NS-YYMM-XXXXX"
        varchar name
        varchar email
        varchar country
        date preferred_start_date
        date preferred_end_date
        int travellers "CHECK 1-100"
        text_array interests
        bool consent_given
        varchar source
        varchar status "New..Closed"
        date follow_up_date
    }
    enquiry_notes { int id PK  int enquiry_id FK  varchar content  varchar author_email }
    testimonials { int id PK  varchar guest_name  bool is_verified  bool is_published "CHECK published=>verified" }
    blog_categories { int id PK  varchar slug UK }
    blog_posts { int id PK  varchar slug UK  text content  varchar status  timestamptz published_at  int category_id FK }
    faqs { int id PK  varchar question  varchar answer  int destination_id FK  bool is_published }
    content_pages { int id PK  varchar slug UK  text content  bool needs_owner_review }
    site_settings { int id PK  varchar key UK  varchar value  varchar group }
```

### Deletion behaviour (deliberate)
* Deleting a **destination**, **tour**, **tour category** or **blog category** never deletes enquiries,
  tours, photos or articles: their foreign key is set to `NULL` so history is kept.
* Deleting a **tour** cascades to its itinerary days; deleting an **enquiry** cascades to its notes
  (used for data-deletion requests).
* Images are stored on disk (`backend/src/Vintage.Api/wwwroot/uploads/yyyy/MM/<guid>.jpg`); only the
  path + alt text are stored in PostgreSQL.

## Running the script in pgAdmin 4

1. Open pgAdmin 4 → connect to **PostgreSQL 18** (localhost:5432).
2. Right-click **Databases → Create → Database…** → *Database* = `Vintage`, *Owner* = `postgres` → **Save**.
   (Skip if the API already created it.)
3. Select the `Vintage` database → **Tools → Query Tool**.
4. **Open File** (folder icon) → choose `database/01_schema.sql` → press **F5 / Execute**.
5. Refresh **Vintage → Schemas → public → Tables** to see the tables.
6. Inspect data, e.g. right-click `tours` → **View/Edit Data → All Rows**, or run:

```sql
SELECT reference, name, country, status, created_at
FROM enquiries ORDER BY created_at DESC;

SELECT t.title, d.name AS destination, c.name AS category, t.status
FROM tours t
LEFT JOIN destinations d ON d.id = t.destination_id
LEFT JOIN tour_categories c ON c.id = t.category_id;
```

7. To load demo data without the API: open `02_demo_seed.sql` in the Query Tool and execute it
   *after* the schema script. (Run the API instead if you also want the admin user created.)

## Regenerating the script after model changes

```powershell
cd backend
dotnet ef migrations add <Name> -p src/Vintage.Infrastructure -s src/Vintage.Api -o Data/Migrations
dotnet ef migrations script -p src/Vintage.Infrastructure -s src/Vintage.Api --idempotent -o ..\database\01_schema.sql
```

Review the generated migration before applying it — **destructive changes (dropping columns/tables)
must be approved first and backed up** (`pg_dump -Fc Vintage > vintage_backup.dump`).
