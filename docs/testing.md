# ทดสอบ Service

ใช้ .NET SDK 10 สำหรับชุดทดสอบ [Workora.Tests](../tests/Workora.Tests) รันจากรากโปรเจกต์

```powershell
dotnet build Workora.sln
dotnet test Workora.sln
```

xUnit ตรวจขอบเขตรหัสผ่าน Unicode, การแบ่งหน้า และ SpaceService ผ่านนาฬิกาคงที่กับข้อมูลจำลองที่ขอบเขต repository เพื่อทดสอบเวลาเปิดปิด การแปลงเวลา และการค้นหาชั่วโมงต่อเนื่อง การตรวจฐานข้อมูลใช้ PostgreSQL จริงในขั้นถัดไป

## ทดสอบ HTTP และ PostgreSQL

```powershell
./scripts/test-integration.ps1
```

[ตัวรัน](../scripts/test-integration.ps1) สร้าง Compose project ชื่อสุ่มจาก [ไฟล์สำหรับทดสอบ](../tests/integration/compose.yaml) PostgreSQL ใช้ tmpfs ภายใน container และ API เปิดพอร์ตชั่วคราวเฉพาะ loopback จึงรันได้ขณะระบบหลักเปิดอยู่ สคริปต์รอ migration แล้วลง fixtures ก่อนเรียก [ชุดทดสอบ HTTP](../tests/integration/booking.ps1) ซึ่งตรวจ role การจองซ้อน สิทธิ์เจ้าของ สถานะชำระเงิน ปฏิทิน และการคืนช่วงเวลา สคริปต์หยุดชุดทดสอบใน finally

## ตรวจร่วมกับ Portal

ติดตั้ง Node.js 24 และเตรียม production build ใน repo ข้างเคียงก่อน

```powershell
Push-Location ../workora-portal
npm ci
npm run check
Pop-Location
./scripts/test-integration.ps1 -PortalPath ../workora-portal
```

ตัวรันสร้างแอดมินชั่วคราวในฐานทดสอบ ส่งค่าผ่าน stdin ให้ Portal เปิด Next บนพอร์ตว่าง แล้วตรวจหน้าสาธารณะ redirect และชุด integration ทั้งหมด ใช้วันจองอีกห้าวันข้างหน้าเพื่ออยู่ในช่วงสิทธิ์สมาชิก ชุดนี้ไม่ใช้บัญชีจริง Google หรือ R2

ถ้าเริ่มไม่ได้ให้ตรวจ `docker version`, `docker compose version` และ `$PSVersionTable.PSVersion` ถ้า Portal ไม่มี BUILD_ID ให้สร้าง build ใหม่ หากแก้ข้าม repo ให้สร้าง build ใหม่ทุกครั้งก่อนตรวจร่วมกัน

[CI](../.github/workflows/ci.yml) ตรวจ solution, migrations และ HTTP ของ Service แยกจาก Portal
