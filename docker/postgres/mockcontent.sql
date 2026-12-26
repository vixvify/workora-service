-- Optional local demo only. Never replace a publication created by an administrator.
-- Use only with an empty Portal configuration, including contact details.
WITH initial AS (SELECT gen_random_uuid() AS revision)
INSERT INTO portal_publications (id, revision, content)
SELECT 1, revision, jsonb_build_object('revision', revision) || $demo$
{
  "plans": [
    {
      "id": "demo-local", "name": "Local 5", "monthlyPrice": 1490, "deskDays": 5,
      "meetingHours": 2, "allBranches": false,
      "description": "แพ็กเกจตัวอย่างสำหรับคนที่มีสาขาประจำ แวะมาทำงานสัปดาห์ละครั้ง"
    },
    {
      "id": "demo-flex", "name": "Flex 12", "monthlyPrice": 3290, "deskDays": 12,
      "meetingHours": 5, "allBranches": true,
      "description": "แพ็กเกจตัวอย่างสำหรับคนที่สลับสาขาและต้องการห้องประชุมเป็นครั้งคราว"
    },
    {
      "id": "demo-unlimited", "name": "Everyday", "monthlyPrice": 5990, "deskDays": null,
      "meetingHours": 10, "allBranches": true,
      "description": "แพ็กเกจตัวอย่างสำหรับคนที่ใช้โต๊ะทำงานเป็นประจำและนัดประชุมทุกสัปดาห์"
    }
  ],
  "faq": [
    {
      "id": "demo-booking", "question": "จองพื้นที่ล่วงหน้าอย่างไร",
      "answer": "เข้าสู่ระบบ เลือกพื้นที่และวันที่ ตรวจสอบช่วงเวลาว่าง แล้วเลือกเวลาเริ่มและระยะเวลา ตรวจสอบยอดก่อนยืนยันการจอง"
    },
    {
      "id": "demo-cancel", "question": "ยกเลิกแล้วจะได้สิทธิ์สมาชิกคืนไหม",
      "answer": "ยกเลิกได้ก่อนถึงเวลาเริ่มจากหน้าการจองของฉัน ระบบจะคืนชั่วโมงห้องประชุมให้ทันที สำหรับโต๊ะทำงานจะคืนวันเมื่อไม่มีรายการใช้สิทธิ์อื่นในวันเดียวกัน"
    },
    {
      "id": "demo-charge", "question": "มีการตัดเงินจริงหรือต่ออายุอัตโนมัติไหม",
      "answer": "ระบบตัวอย่างใช้การชำระเงินจำลองทั้งการจองและการสมัครสมาชิก ไม่มีการตัดเงินจริง แพ็กเกจมีอายุหนึ่งเดือนและไม่ต่ออายุอัตโนมัติ"
    }
  ],
  "promotions": [
    {
      "id": "demo-desk", "title": "สิทธิ์โต๊ะทำงานสำหรับสมาชิก", "offer": "จองหลายช่วง นับเพียง 1 วัน",
      "description": "กลับมาทำงานต่อหลังพักเที่ยงได้โดยไม่เสียสิทธิ์เพิ่ม เมื่อจองโต๊ะแยกเป็นช่วงเช้าและช่วงบ่ายในวันเดียวกัน",
      "terms": ["สำหรับโต๊ะทำงานในสาขาที่แพ็กเกจครอบคลุม", "ใช้สิทธิ์ได้ครั้งละหนึ่งโต๊ะและขึ้นอยู่กับช่วงเวลาว่าง"]
    }
  ],
  "contact": null
}
$demo$::jsonb
FROM initial
ON CONFLICT (id) DO NOTHING;
