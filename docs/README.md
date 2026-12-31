# Workora Service

คู่มือสำหรับพัฒนาและทดสอบ API บน .NET 10, EF Core และ PostgreSQL 17

- [สัญญา API และขอบเขตของแต่ละชั้น](architecture.md)
- [ชุดทดสอบและวิธีแก้เมื่อรันไม่ผ่าน](testing.md)
- [ตารางฐานข้อมูลและการตั้งค่าเพิ่มเติม](../README.md#database-schema)

## เปิดระบบในเครื่อง

ใช้ Docker Desktop ที่รัน Linux containers, Compose v2 ขึ้นไป และ PowerShell 7.4 ขึ้นไป รันจากรากของ repo ถ้ามีไฟล์ `.env` อยู่แล้วให้เก็บค่าเดิมไว้

```powershell
if (!(Test-Path .env)) { Copy-Item .env.example .env }
```

กำหนด `POSTGRES_PASSWORD` ใน `.env` ก่อนเปิดระบบครั้งแรก ใช้ค่าเดิมของ volume หากเคยสร้างฐานข้อมูลไว้แล้ว

```powershell
./scripts/start.ps1
Invoke-RestMethod http://127.0.0.1:5104/api/branches
```

สคริปต์สร้างและเปิดบริการตาม [compose.yaml](../compose.yaml) แล้วรอจน API ตอบได้ ฐานข้อมูลหลักชื่อ `workora` เปิดที่ `127.0.0.1:5433` ส่วน API ใช้ `db:5432` ภายใน Docker เมื่อเริ่ม API ระบบจะลง migration ที่ยังขาดก่อนเปิดรับคำขอ

| คำสั่ง | ผลต่อข้อมูล |
| --- | --- |
| `./scripts/start.ps1 -SeedCatalog` | เพิ่มสาขา พื้นที่ และการจองตัวอย่างจาก [mockdata.sql](../docker/postgres/mockdata.sql) วันที่อิงวันแรกที่โหลดตามเวลาไทย |
| `./scripts/start.ps1 -SeedContent` | เพิ่มแพ็กเกจและเนื้อหาตัวอย่างเมื่อยังไม่มี publication ใช้เฉพาะเครื่องเดโมที่ยังไม่มีการตั้งค่าเนื้อหา |
| `docker compose stop` | หยุดบริการโดยเก็บ volume ไว้ |
| `docker compose logs --tail 80 api` | ตรวจข้อผิดพลาดตอนเริ่มระบบและลง migration |

เลือกทั้งสองแฟล็กพร้อมกันได้ บัญชีตัวอย่างถูกปิดไว้ ให้สมัครผ่าน Portal ก่อน [ตั้งแอดมินคนแรก](../README.md#admin-area) แล้วลงชื่อเข้าใช้อีกครั้ง

## บริการเสริม

- ตั้งค่า Google ใน Service ให้ callback ตรงกับ origin ของ Portal และเส้นทาง `/api/auth/google/callback`
- ตั้ง `R2_*` เฉพาะฝั่ง Service เมื่อใช้การอัปโหลดรูป แยก public URL ออกจากข้อมูลลับของ bucket
- หากยังไม่มีช่องทางติดต่อส่วนกลาง ให้เผยแพร่ที่ `/admin/content` ข้อมูลที่เผยแพร่แล้วมีลำดับสูงกว่าค่าจาก environment
- การจ่ายเงินใช้ Mock ไม่มีการตัดเงินจริง การยกเลิกเก็บประวัติการชำระเงินไว้
