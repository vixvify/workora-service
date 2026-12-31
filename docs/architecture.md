# เส้นทางของคำขอ

| ที่อยู่ | หน้าที่ |
| --- | --- |
| [Api](../src/Workora.Api) | ผูก route กับ controller และประกอบ dependencies ใน Program.cs |
| [Web](../src/Workora.Web) | รับข้อมูล ตรวจ session และ role แปลงข้อผิดพลาดและผลลัพธ์เป็น HTTP |
| [Application](../src/Workora.Application) | แยกตามฟีเจอร์ วางกฎใน Validation กำหนดสัญญา repository และแปลงผลลัพธ์ด้วย factory |
| [Domain](../src/Workora.Domain) | เก็บ entity, enum และพฤติกรรมของข้อมูล |
| [Infrastructure](../src/Workora.Infrastructure) | ทำงานกับ EF Core, PostgreSQL, Google และ R2 |

Repository ส่งต่อ exception เดิม ตัวตรวจชนิดข้อผิดพลาดฐานข้อมูลอยู่ใน Infrastructure ส่วน service จับเฉพาะกรณีที่รู้จักและแปลงเป็น error ของโมดูล [ApiErrors](../src/Workora.Web/Responses/ApiErrors.cs) กำหนด HTTP status และรูปแบบ response กลาง

## ตัวอย่างการจอง

1. เรียก `GET /api/spaces?date=YYYY-MM-DD&time=10&durationHours=2` เพื่อหาช่วงที่ว่างต่อเนื่อง หากละเวลา ระบบจะหา `matchingStartHour` แรกที่พอดีในวันนั้น
2. ใช้ `GET /api/spaces/{id}/availability?date=YYYY-MM-DD` เพื่อตรวจตาราง ระบุวันที่และชั่วโมงตามกรุงเทพฯ ข้อมูลจองในฐานข้อมูลเก็บเป็น UTC
3. ส่ง `spaceId`, `date`, `startHour` และ `durationHours` ไปที่ `POST /api/bookings/quote` พร้อม Bearer session การตรวจราคายังไม่กันที่
4. ส่งข้อมูลเดิมพร้อม `expectedTotal` ไปที่ `POST /api/bookings` ระบบบันทึกการจองและการชำระเงินใน transaction เดียว ฐานข้อมูลเป็นตัวป้องกันการจองซ้อนเมื่อมีคำขอพร้อมกัน
5. เจ้าของเรียก `GET /api/bookings` ดูประวัติ, `GET /api/bookings/{id}/calendar` รับไฟล์ .ics หรือ `POST /api/bookings/{id}/cancel` เพื่อยกเลิกก่อนเริ่ม ไฟล์ปฏิทินที่นำเข้าแล้วไม่อัปเดตอัตโนมัติ

## ข้อผิดพลาดที่ผู้เรียกต้องแยก

| HTTP | statusCode | การตอบสนอง |
| --- | --- | --- |
| 400 | VALIDATION_ERROR | ตรวจ errors ของฟิลด์และรูปแบบข้อมูล |
| 401 / 403 | UNAUTHORIZED / FORBIDDEN | ขอ session ใหม่ หรือตรวจสิทธิ์ตามสถานะ |
| 404 | BOOKING_NOT_FOUND | รายการไม่อยู่ในขอบเขตของผู้ใช้ หรือส่งออกไม่ได้ |
| 409 | SLOT_UNAVAILABLE / QUOTE_CHANGED | โหลดเวลาและยอดใหม่ก่อนยืนยัน |
| 409 | STALE_UPDATE | โหลดข้อมูลล่าสุดก่อนแก้ซ้ำ |
| 503 | CONTACT_UNAVAILABLE | แสดงลิงก์ไปสาขาเมื่อยังไม่มีข้อมูลกลางเท่านั้น |

ดู [รายละเอียด API และข้อมูล](../README.md#workora-portal-api) และ [แนวทางทดสอบ](testing.md)
