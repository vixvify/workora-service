-- Demo fixtures for the Workora development database. Apply after EF Core migrations.
BEGIN;

INSERT INTO public.branches
    (id, name, description, address, image_url, image_alt, district, transit, open_time, close_time, latitude, longitude)
VALUES
    ('7c020000-0000-4000-8000-000000000001', 'Workora อารีย์', 'พื้นที่ทำงานและห้องประชุมในย่านอารีย์',
     'ย่านอารีย์ แขวงสามเสนใน เขตพญาไท กรุงเทพฯ', '/images/workora/shared-desk.webp', 'โต๊ะทำงานส่วนกลาง',
     'อารีย์', 'BTS อารีย์', '09:00', '19:00', 13.7797, 100.5446),
    ('7c020000-0000-4000-8000-000000000002', 'Workora สีลม', 'พื้นที่ทำงานสำหรับทีมใจกลางย่านธุรกิจ',
     'ย่านสีลม แขวงสีลม เขตบางรัก กรุงเทพฯ', '/images/workora/lounge.webp', 'พื้นที่รับรองสีลม',
     'สีลม', 'BTS ศาลาแดง · MRT สีลม', '08:00', '20:00', 13.7284, 100.5342),
    ('7c020000-0000-4000-8000-000000000003', 'Workora อโศก', 'โต๊ะทำงานแบบยืดหยุ่นและห้องทำงานส่วนตัว',
     'ย่านอโศก แขวงคลองตันเหนือ เขตวัฒนา กรุงเทพฯ', '/images/workora/private-office.webp', 'ห้องทำงานส่วนตัว',
     'อโศก', 'BTS อโศก · MRT สุขุมวิท', '09:00', '18:00', 13.7372, 100.5604)
ON CONFLICT (id) DO NOTHING;

INSERT INTO public.spaces
    (id, branch_id, name, description, type, floor, capacity, hourly_rate, image_url, image_alt, amenities)
VALUES
    ('7c020000-0000-4000-8000-000000000011', '7c020000-0000-4000-8000-000000000001',
     'Flex Desk', 'โต๊ะทำงานส่วนกลางพร้อมปลั๊กและแสงธรรมชาติ', 'HotDesk', 1, 1, 120.00,
     '/images/workora/shared-desk.webp', 'โต๊ะไม้ส่วนกลาง', ARRAY['Wi-Fi', 'ปลั๊กไฟ', 'น้ำดื่ม']),
    ('7c020000-0000-4000-8000-000000000012', '7c020000-0000-4000-8000-000000000002',
     'Meeting Studio', 'ห้องประชุมพร้อมจอนำเสนอและอุปกรณ์ประชุมออนไลน์', 'MeetingRoom', 2, 8, 650.00,
     '/images/workora/meeting-room.webp', 'ห้องประชุมพร้อมโต๊ะยาว', ARRAY['Wi-Fi', 'จอนำเสนอ', 'กระดานไวท์บอร์ด']),
    ('7c020000-0000-4000-8000-000000000013', '7c020000-0000-4000-8000-000000000003',
     'Private Suite', 'ห้องทำงานส่วนตัวสำหรับทีมขนาดเล็ก', 'PrivateOffice', 3, 4, 480.00,
     '/images/workora/private-office.webp', 'โต๊ะทำงานในห้องส่วนตัว', ARRAY['Wi-Fi', 'ปลั๊กไฟ', 'เครื่องปรับอากาศ']),
    ('7c020000-0000-4000-8000-000000000014', '7c020000-0000-4000-8000-000000000001',
     'Workshop Room', 'ห้องประชุมสำหรับเวิร์กชอปและระดมความคิด', 'MeetingRoom', 2, 6, 520.00,
     '/images/workora/meeting-room.webp', 'โต๊ะประชุมและกระดาน', ARRAY['Wi-Fi', 'จอนำเสนอ', 'กระดานไวท์บอร์ด']),
    ('7c020000-0000-4000-8000-000000000015', '7c020000-0000-4000-8000-000000000002',
     'Team Office', 'ห้องส่วนตัวสำหรับทำงานร่วมกันและประชุมสั้น ๆ', 'PrivateOffice', 2, 4, 550.00,
     '/images/workora/private-office.webp', 'โต๊ะทำงานกลุ่ม', ARRAY['Wi-Fi', 'เครื่องปรับอากาศ']),
    ('7c020000-0000-4000-8000-000000000016', '7c020000-0000-4000-8000-000000000003',
     'Window Desk', 'โต๊ะทำงานใกล้หน้าต่างสำหรับการใช้งานรายชั่วโมง', 'HotDesk', 1, 1, 150.00,
     '/images/workora/shared-desk.webp', 'โต๊ะทำงานริมหน้าต่าง', ARRAY['Wi-Fi', 'ปลั๊กไฟ', 'น้ำดื่ม'])
ON CONFLICT DO NOTHING;

INSERT INTO public.users (id, first_name, last_name, email, is_active)
VALUES
    ('7c020000-0000-4000-8000-000000000021', 'Demo', 'Customer', 'workora-demo@example.invalid', false)
ON CONFLICT DO NOTHING;

-- One confirmed future reservation creates a visible blocked slot in the Portal.
WITH booking_samples (id, number, space_id, day_offset, start_hour, end_hour, status) AS (
    VALUES
        ('7c020000-0000-4000-8000-000000000031'::uuid, 'MOCK-WORKORA-001',
         '7c020000-0000-4000-8000-000000000011'::uuid, 1, 10, 11, 'Confirmed'),
        ('7c020000-0000-4000-8000-000000000032'::uuid, 'MOCK-WORKORA-002',
         '7c020000-0000-4000-8000-000000000012'::uuid, -1, 13, 15, 'Completed'),
        ('7c020000-0000-4000-8000-000000000033'::uuid, 'MOCK-WORKORA-003',
         '7c020000-0000-4000-8000-000000000013'::uuid, 1, 14, 15, 'Cancelled')
),
bangkok_day AS (
    SELECT (CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Bangkok')::date AS today
)
INSERT INTO public.bookings
    (id, booking_number, user_id, space_id, start_at, end_at, total_amount, status, cancelled_at)
SELECT sample.id, sample.number, customer.id, space.id,
    ((bangkok_day.today + sample.day_offset) + make_time(sample.start_hour, 0, 0)) AT TIME ZONE 'Asia/Bangkok',
    ((bangkok_day.today + sample.day_offset) + make_time(sample.end_hour, 0, 0)) AT TIME ZONE 'Asia/Bangkok',
    space.hourly_rate * (sample.end_hour - sample.start_hour), sample.status,
    CASE WHEN sample.status = 'Cancelled' THEN CURRENT_TIMESTAMP END
FROM booking_samples sample
JOIN public.spaces space ON space.id = sample.space_id
JOIN public.users customer ON customer.id = '7c020000-0000-4000-8000-000000000021'
CROSS JOIN bangkok_day
ON CONFLICT DO NOTHING;

INSERT INTO public.payments (id, booking_id, amount, method, status, paid_at)
SELECT sample.id, booking.id, booking.total_amount, 'Mock', sample.status,
    CASE WHEN sample.status = 'Success' THEN LEAST(CURRENT_TIMESTAMP, booking.start_at - interval '15 minutes') END
FROM (
    VALUES
        ('7c020000-0000-4000-8000-000000000041'::uuid, '7c020000-0000-4000-8000-000000000031'::uuid, 'Success'),
        ('7c020000-0000-4000-8000-000000000042'::uuid, '7c020000-0000-4000-8000-000000000032'::uuid, 'Failed'),
        ('7c020000-0000-4000-8000-000000000043'::uuid, '7c020000-0000-4000-8000-000000000032'::uuid, 'Success')
) AS sample(id, booking_id, status)
JOIN public.bookings booking ON booking.id = sample.booking_id
ON CONFLICT DO NOTHING;

COMMIT;
