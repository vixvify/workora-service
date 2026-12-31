# Workora verification and developer tools

Closed 2027-01-01. Scope covers Workora Service and its sibling Portal. The verification commands and setup requirements are in [docs/testing.md](../docs/testing.md).

1. อ่านกฎกลางและตรวจสถานะงานเดิม — Verified. Started from Service f6b45b4 and Portal 64569cc with clean working trees.
2. ตรวจช่องว่างและแก้ปัญหาที่พบทั้งสองฝั่ง — Verified. Fixed the enrollment parameter shadowing the request helper and the lint failure in the Portal error tests. The new regression test exercises MembershipService directly.
3. เพิ่ม `/tests` สำหรับ Service — Verified. `dotnet build Workora.sln` and `dotnet test Workora.sln` passed with 19 tests. The HTTP checks exercised real PostgreSQL constraints, roles, mock payment, calendar and cancellation.
4. เพิ่ม `/scripts` และ `/docs` ให้ทั้งสองโปรเจกต์ — Verified. Local Markdown links resolved. Two runs of `scripts/start.ps1 -SeedCatalog -SeedContent` against a temporary Compose stack kept six spaces and three plans.
5. ทดสอบกับ PostgreSQL ตรวจหน้าเว็บและทบทวน diff — Verified locally. Portal `npm run check` passed with 20 unit tests. The combined runner checked 11 routes and passed six integration tests. Chromium at 390 and 1440 pixels covered enrollment, reload, a booking covered by membership, calendar download, cancellation and contact.

Verification used temporary Compose projects with PostgreSQL 17 on tmpfs. External Google and R2 calls and remote GitHub Actions were outside the local checks.
