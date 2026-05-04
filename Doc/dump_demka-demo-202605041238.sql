--
-- PostgreSQL database dump
--

-- Dumped from database version 15.6
-- Dumped by pg_dump version 15.6

-- Started on 2026-05-04 12:38:58

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- TOC entry 12 (class 2615 OID 39306)
-- Name: public8; Type: SCHEMA; Schema: -; Owner: postgres
--

CREATE SCHEMA public8;


ALTER SCHEMA public8 OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 354 (class 1259 OID 39372)
-- Name: additional_services; Type: TABLE; Schema: public8; Owner: postgres
--

CREATE TABLE public8.additional_services (
    id integer NOT NULL,
    name text NOT NULL,
    cost numeric(10,2),
    description text
);


ALTER TABLE public8.additional_services OWNER TO postgres;

--
-- TOC entry 353 (class 1259 OID 39371)
-- Name: additional_services_id_seq; Type: SEQUENCE; Schema: public8; Owner: postgres
--

CREATE SEQUENCE public8.additional_services_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public8.additional_services_id_seq OWNER TO postgres;

--
-- TOC entry 3580 (class 0 OID 0)
-- Dependencies: 353
-- Name: additional_services_id_seq; Type: SEQUENCE OWNED BY; Schema: public8; Owner: postgres
--

ALTER SEQUENCE public8.additional_services_id_seq OWNED BY public8.additional_services.id;


--
-- TOC entry 346 (class 1259 OID 39326)
-- Name: amenities; Type: TABLE; Schema: public8; Owner: postgres
--

CREATE TABLE public8.amenities (
    id integer NOT NULL,
    name text NOT NULL
);


ALTER TABLE public8.amenities OWNER TO postgres;

--
-- TOC entry 345 (class 1259 OID 39325)
-- Name: amenities_id_seq; Type: SEQUENCE; Schema: public8; Owner: postgres
--

CREATE SEQUENCE public8.amenities_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public8.amenities_id_seq OWNER TO postgres;

--
-- TOC entry 3581 (class 0 OID 0)
-- Dependencies: 345
-- Name: amenities_id_seq; Type: SEQUENCE OWNED BY; Schema: public8; Owner: postgres
--

ALTER SEQUENCE public8.amenities_id_seq OWNED BY public8.amenities.id;


--
-- TOC entry 358 (class 1259 OID 39417)
-- Name: booking_services; Type: TABLE; Schema: public8; Owner: postgres
--

CREATE TABLE public8.booking_services (
    booking_id integer NOT NULL,
    service_id integer NOT NULL
);


ALTER TABLE public8.booking_services OWNER TO postgres;

--
-- TOC entry 348 (class 1259 OID 39335)
-- Name: booking_statuses; Type: TABLE; Schema: public8; Owner: postgres
--

CREATE TABLE public8.booking_statuses (
    id integer NOT NULL,
    name text NOT NULL
);


ALTER TABLE public8.booking_statuses OWNER TO postgres;

--
-- TOC entry 347 (class 1259 OID 39334)
-- Name: booking_statuses_id_seq; Type: SEQUENCE; Schema: public8; Owner: postgres
--

CREATE SEQUENCE public8.booking_statuses_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public8.booking_statuses_id_seq OWNER TO postgres;

--
-- TOC entry 3582 (class 0 OID 0)
-- Dependencies: 347
-- Name: booking_statuses_id_seq; Type: SEQUENCE OWNED BY; Schema: public8; Owner: postgres
--

ALTER SEQUENCE public8.booking_statuses_id_seq OWNED BY public8.booking_statuses.id;


--
-- TOC entry 356 (class 1259 OID 39381)
-- Name: bookings; Type: TABLE; Schema: public8; Owner: postgres
--

CREATE TABLE public8.bookings (
    id integer NOT NULL,
    client_id integer NOT NULL,
    room_id integer NOT NULL,
    status_id integer NOT NULL,
    start_time timestamp without time zone NOT NULL,
    duration_hours numeric(10,2),
    created_at date NOT NULL
);


ALTER TABLE public8.bookings OWNER TO postgres;

--
-- TOC entry 355 (class 1259 OID 39380)
-- Name: bookings_id_seq; Type: SEQUENCE; Schema: public8; Owner: postgres
--

CREATE SEQUENCE public8.bookings_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public8.bookings_id_seq OWNER TO postgres;

--
-- TOC entry 3583 (class 0 OID 0)
-- Dependencies: 355
-- Name: bookings_id_seq; Type: SEQUENCE OWNED BY; Schema: public8; Owner: postgres
--

ALTER SEQUENCE public8.bookings_id_seq OWNED BY public8.bookings.id;


--
-- TOC entry 342 (class 1259 OID 39308)
-- Name: roles; Type: TABLE; Schema: public8; Owner: postgres
--

CREATE TABLE public8.roles (
    id integer NOT NULL,
    name text NOT NULL
);


ALTER TABLE public8.roles OWNER TO postgres;

--
-- TOC entry 341 (class 1259 OID 39307)
-- Name: roles_id_seq; Type: SEQUENCE; Schema: public8; Owner: postgres
--

CREATE SEQUENCE public8.roles_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public8.roles_id_seq OWNER TO postgres;

--
-- TOC entry 3584 (class 0 OID 0)
-- Dependencies: 341
-- Name: roles_id_seq; Type: SEQUENCE OWNED BY; Schema: public8; Owner: postgres
--

ALTER SEQUENCE public8.roles_id_seq OWNED BY public8.roles.id;


--
-- TOC entry 357 (class 1259 OID 39402)
-- Name: room_amenities; Type: TABLE; Schema: public8; Owner: postgres
--

CREATE TABLE public8.room_amenities (
    room_id integer NOT NULL,
    amenity_id integer NOT NULL
);


ALTER TABLE public8.room_amenities OWNER TO postgres;

--
-- TOC entry 344 (class 1259 OID 39317)
-- Name: room_types; Type: TABLE; Schema: public8; Owner: postgres
--

CREATE TABLE public8.room_types (
    id integer NOT NULL,
    name text NOT NULL
);


ALTER TABLE public8.room_types OWNER TO postgres;

--
-- TOC entry 343 (class 1259 OID 39316)
-- Name: room_types_id_seq; Type: SEQUENCE; Schema: public8; Owner: postgres
--

CREATE SEQUENCE public8.room_types_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public8.room_types_id_seq OWNER TO postgres;

--
-- TOC entry 3585 (class 0 OID 0)
-- Dependencies: 343
-- Name: room_types_id_seq; Type: SEQUENCE OWNED BY; Schema: public8; Owner: postgres
--

ALTER SEQUENCE public8.room_types_id_seq OWNED BY public8.room_types.id;


--
-- TOC entry 352 (class 1259 OID 39358)
-- Name: rooms; Type: TABLE; Schema: public8; Owner: postgres
--

CREATE TABLE public8.rooms (
    id integer NOT NULL,
    type_id integer NOT NULL,
    name text NOT NULL,
    capacity integer NOT NULL,
    hourly_cost numeric(10,2),
    min_booking_hours integer NOT NULL,
    discount integer,
    description text,
    rating numeric(10,2),
    photo_path text
);


ALTER TABLE public8.rooms OWNER TO postgres;

--
-- TOC entry 351 (class 1259 OID 39357)
-- Name: rooms_id_seq; Type: SEQUENCE; Schema: public8; Owner: postgres
--

CREATE SEQUENCE public8.rooms_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public8.rooms_id_seq OWNER TO postgres;

--
-- TOC entry 3586 (class 0 OID 0)
-- Dependencies: 351
-- Name: rooms_id_seq; Type: SEQUENCE OWNED BY; Schema: public8; Owner: postgres
--

ALTER SEQUENCE public8.rooms_id_seq OWNED BY public8.rooms.id;


--
-- TOC entry 350 (class 1259 OID 39344)
-- Name: users; Type: TABLE; Schema: public8; Owner: postgres
--

CREATE TABLE public8.users (
    id integer NOT NULL,
    role_id integer NOT NULL,
    full_name text NOT NULL,
    email text NOT NULL,
    phone text,
    password text NOT NULL
);


ALTER TABLE public8.users OWNER TO postgres;

--
-- TOC entry 349 (class 1259 OID 39343)
-- Name: users_id_seq; Type: SEQUENCE; Schema: public8; Owner: postgres
--

CREATE SEQUENCE public8.users_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public8.users_id_seq OWNER TO postgres;

--
-- TOC entry 3587 (class 0 OID 0)
-- Dependencies: 349
-- Name: users_id_seq; Type: SEQUENCE OWNED BY; Schema: public8; Owner: postgres
--

ALTER SEQUENCE public8.users_id_seq OWNED BY public8.users.id;


--
-- TOC entry 3384 (class 2604 OID 39375)
-- Name: additional_services id; Type: DEFAULT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.additional_services ALTER COLUMN id SET DEFAULT nextval('public8.additional_services_id_seq'::regclass);


--
-- TOC entry 3380 (class 2604 OID 39329)
-- Name: amenities id; Type: DEFAULT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.amenities ALTER COLUMN id SET DEFAULT nextval('public8.amenities_id_seq'::regclass);


--
-- TOC entry 3381 (class 2604 OID 39338)
-- Name: booking_statuses id; Type: DEFAULT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.booking_statuses ALTER COLUMN id SET DEFAULT nextval('public8.booking_statuses_id_seq'::regclass);


--
-- TOC entry 3385 (class 2604 OID 39384)
-- Name: bookings id; Type: DEFAULT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.bookings ALTER COLUMN id SET DEFAULT nextval('public8.bookings_id_seq'::regclass);


--
-- TOC entry 3378 (class 2604 OID 39311)
-- Name: roles id; Type: DEFAULT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.roles ALTER COLUMN id SET DEFAULT nextval('public8.roles_id_seq'::regclass);


--
-- TOC entry 3379 (class 2604 OID 39320)
-- Name: room_types id; Type: DEFAULT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.room_types ALTER COLUMN id SET DEFAULT nextval('public8.room_types_id_seq'::regclass);


--
-- TOC entry 3383 (class 2604 OID 39361)
-- Name: rooms id; Type: DEFAULT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.rooms ALTER COLUMN id SET DEFAULT nextval('public8.rooms_id_seq'::regclass);


--
-- TOC entry 3382 (class 2604 OID 39347)
-- Name: users id; Type: DEFAULT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.users ALTER COLUMN id SET DEFAULT nextval('public8.users_id_seq'::regclass);


--
-- TOC entry 3570 (class 0 OID 39372)
-- Dependencies: 354
-- Data for Name: additional_services; Type: TABLE DATA; Schema: public8; Owner: postgres
--

INSERT INTO public8.additional_services VALUES (1, 'Аренда ноутбука', 500.00, 'Ноутбук с установленным ПО');
INSERT INTO public8.additional_services VALUES (2, 'Кофе-брейк', 300.00, 'Кофе, чай, печенье на человека');
INSERT INTO public8.additional_services VALUES (3, 'Флипчарт', 400.00, 'Маркерная доска с комплектом маркеров');
INSERT INTO public8.additional_services VALUES (4, 'Проектор дополнительный', 600.00, 'Переносной проектор');


--
-- TOC entry 3562 (class 0 OID 39326)
-- Dependencies: 346
-- Data for Name: amenities; Type: TABLE DATA; Schema: public8; Owner: postgres
--

INSERT INTO public8.amenities VALUES (1, 'Wi-Fi');
INSERT INTO public8.amenities VALUES (2, 'Проектор');
INSERT INTO public8.amenities VALUES (3, 'Маркерная доска');
INSERT INTO public8.amenities VALUES (4, 'Кондиционер');
INSERT INTO public8.amenities VALUES (5, 'Кулер');
INSERT INTO public8.amenities VALUES (6, 'Розетки');
INSERT INTO public8.amenities VALUES (7, 'Акустика');
INSERT INTO public8.amenities VALUES (8, 'Микрофоны');
INSERT INTO public8.amenities VALUES (9, 'Флипчарт');


--
-- TOC entry 3574 (class 0 OID 39417)
-- Dependencies: 358
-- Data for Name: booking_services; Type: TABLE DATA; Schema: public8; Owner: postgres
--

INSERT INTO public8.booking_services VALUES (1, 3);
INSERT INTO public8.booking_services VALUES (2, 2);
INSERT INTO public8.booking_services VALUES (2, 1);
INSERT INTO public8.booking_services VALUES (3, 1);


--
-- TOC entry 3564 (class 0 OID 39335)
-- Dependencies: 348
-- Data for Name: booking_statuses; Type: TABLE DATA; Schema: public8; Owner: postgres
--

INSERT INTO public8.booking_statuses VALUES (1, 'Новое');
INSERT INTO public8.booking_statuses VALUES (2, 'Подтверждено');
INSERT INTO public8.booking_statuses VALUES (3, 'Отменено');


--
-- TOC entry 3572 (class 0 OID 39381)
-- Dependencies: 356
-- Data for Name: bookings; Type: TABLE DATA; Schema: public8; Owner: postgres
--

INSERT INTO public8.bookings VALUES (1, 5, 1, 2, '2025-04-15 10:00:00', 2.00, '2025-04-01');
INSERT INTO public8.bookings VALUES (2, 6, 2, 1, '2025-04-16 14:00:00', 3.00, '2025-04-02');
INSERT INTO public8.bookings VALUES (3, 5, 4, 2, '2025-04-20 11:00:00', 4.00, '2025-04-05');
INSERT INTO public8.bookings VALUES (4, 6, 3, 3, '2025-04-18 09:00:00', 8.00, '2025-04-03');


--
-- TOC entry 3558 (class 0 OID 39308)
-- Dependencies: 342
-- Data for Name: roles; Type: TABLE DATA; Schema: public8; Owner: postgres
--

INSERT INTO public8.roles VALUES (1, 'Клиент');
INSERT INTO public8.roles VALUES (2, 'Оператор');
INSERT INTO public8.roles VALUES (3, 'Администратор');


--
-- TOC entry 3573 (class 0 OID 39402)
-- Dependencies: 357
-- Data for Name: room_amenities; Type: TABLE DATA; Schema: public8; Owner: postgres
--

INSERT INTO public8.room_amenities VALUES (1, 1);
INSERT INTO public8.room_amenities VALUES (1, 2);
INSERT INTO public8.room_amenities VALUES (1, 3);
INSERT INTO public8.room_amenities VALUES (2, 1);
INSERT INTO public8.room_amenities VALUES (2, 2);
INSERT INTO public8.room_amenities VALUES (2, 4);
INSERT INTO public8.room_amenities VALUES (3, 1);
INSERT INTO public8.room_amenities VALUES (3, 5);
INSERT INTO public8.room_amenities VALUES (3, 6);
INSERT INTO public8.room_amenities VALUES (4, 1);
INSERT INTO public8.room_amenities VALUES (4, 2);
INSERT INTO public8.room_amenities VALUES (4, 4);
INSERT INTO public8.room_amenities VALUES (4, 9);
INSERT INTO public8.room_amenities VALUES (5, 1);
INSERT INTO public8.room_amenities VALUES (5, 2);
INSERT INTO public8.room_amenities VALUES (5, 7);
INSERT INTO public8.room_amenities VALUES (5, 8);
INSERT INTO public8.room_amenities VALUES (6, 1);
INSERT INTO public8.room_amenities VALUES (6, 4);


--
-- TOC entry 3560 (class 0 OID 39317)
-- Dependencies: 344
-- Data for Name: room_types; Type: TABLE DATA; Schema: public8; Owner: postgres
--

INSERT INTO public8.room_types VALUES (1, 'Переговорная');
INSERT INTO public8.room_types VALUES (2, 'Рабочее место');
INSERT INTO public8.room_types VALUES (3, 'Офис');
INSERT INTO public8.room_types VALUES (4, 'Лекторий');


--
-- TOC entry 3568 (class 0 OID 39358)
-- Dependencies: 352
-- Data for Name: rooms; Type: TABLE DATA; Schema: public8; Owner: postgres
--

INSERT INTO public8.rooms VALUES (1, 1, 'Лофт №1', 6, 1200.00, 2, 0, 'Уютная переговорная с панорамным окном', 4.20, 'loft1.jpg');
INSERT INTO public8.rooms VALUES (2, 1, 'Зеленая комната', 8, 1500.00, 2, 10, 'Оформлена живыми растениями', 4.70, 'green-room.jpg');
INSERT INTO public8.rooms VALUES (3, 2, 'Open Space', 20, 350.00, 1, 0, 'Общая зона с комфортными креслами', 4.00, 'open-space-room.jpg');
INSERT INTO public8.rooms VALUES (4, 1, 'Бизнес-зал', 12, 2000.00, 2, 15, 'Премиум-класс, кожаные кресла', 4.80, 'busines_room.jpg');
INSERT INTO public8.rooms VALUES (5, 4, 'Медиа-студия', 30, 3500.00, 3, 0, 'Для презентаций и вебинаров', 4.50, 'media-room.jpg');
INSERT INTO public8.rooms VALUES (6, 3, 'Кабинет №5', 4, 800.00, 1, 5, 'Изолированный кабинет для переговоров', 4.10, 'cab5.jpg');


--
-- TOC entry 3566 (class 0 OID 39344)
-- Dependencies: 350
-- Data for Name: users; Type: TABLE DATA; Schema: public8; Owner: postgres
--

INSERT INTO public8.users VALUES (1, 3, 'Воронов Андрей Михайлович', 'a.voronov@cowork.ru', '79161234567', 'admin2024');
INSERT INTO public8.users VALUES (2, 3, 'Белова Екатерина Дмитриевна', 'e.belova@cowork.ru', '79269876543', 'admin2024');
INSERT INTO public8.users VALUES (3, 2, 'Новиков Павел Сергеевич', 'p.novikov@cowork.ru', '79031234567', 'oper123');
INSERT INTO public8.users VALUES (4, 2, 'Морозова Ирина Алексеевна', 'i.morozova@cowork.ru', '79151112233', 'oper123');
INSERT INTO public8.users VALUES (5, 1, 'Тимофеев Артем Денисович', 'artem.t@mail.ru', '79264567890', 'client321');
INSERT INTO public8.users VALUES (6, 1, 'Крылова Светлана Игоревна', 'svetlana.k@yandex.ru', '79097654321', 'client321');


--
-- TOC entry 3588 (class 0 OID 0)
-- Dependencies: 353
-- Name: additional_services_id_seq; Type: SEQUENCE SET; Schema: public8; Owner: postgres
--

SELECT pg_catalog.setval('public8.additional_services_id_seq', 4, true);


--
-- TOC entry 3589 (class 0 OID 0)
-- Dependencies: 345
-- Name: amenities_id_seq; Type: SEQUENCE SET; Schema: public8; Owner: postgres
--

SELECT pg_catalog.setval('public8.amenities_id_seq', 9, true);


--
-- TOC entry 3590 (class 0 OID 0)
-- Dependencies: 347
-- Name: booking_statuses_id_seq; Type: SEQUENCE SET; Schema: public8; Owner: postgres
--

SELECT pg_catalog.setval('public8.booking_statuses_id_seq', 3, true);


--
-- TOC entry 3591 (class 0 OID 0)
-- Dependencies: 355
-- Name: bookings_id_seq; Type: SEQUENCE SET; Schema: public8; Owner: postgres
--

SELECT pg_catalog.setval('public8.bookings_id_seq', 4, true);


--
-- TOC entry 3592 (class 0 OID 0)
-- Dependencies: 341
-- Name: roles_id_seq; Type: SEQUENCE SET; Schema: public8; Owner: postgres
--

SELECT pg_catalog.setval('public8.roles_id_seq', 3, true);


--
-- TOC entry 3593 (class 0 OID 0)
-- Dependencies: 343
-- Name: room_types_id_seq; Type: SEQUENCE SET; Schema: public8; Owner: postgres
--

SELECT pg_catalog.setval('public8.room_types_id_seq', 4, true);


--
-- TOC entry 3594 (class 0 OID 0)
-- Dependencies: 351
-- Name: rooms_id_seq; Type: SEQUENCE SET; Schema: public8; Owner: postgres
--

SELECT pg_catalog.setval('public8.rooms_id_seq', 6, true);


--
-- TOC entry 3595 (class 0 OID 0)
-- Dependencies: 349
-- Name: users_id_seq; Type: SEQUENCE SET; Schema: public8; Owner: postgres
--

SELECT pg_catalog.setval('public8.users_id_seq', 6, true);


--
-- TOC entry 3399 (class 2606 OID 39379)
-- Name: additional_services additional_services_pkey; Type: CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.additional_services
    ADD CONSTRAINT additional_services_pkey PRIMARY KEY (id);


--
-- TOC entry 3391 (class 2606 OID 39333)
-- Name: amenities amenities_pkey; Type: CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.amenities
    ADD CONSTRAINT amenities_pkey PRIMARY KEY (id);


--
-- TOC entry 3405 (class 2606 OID 39421)
-- Name: booking_services booking_services_pkey; Type: CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.booking_services
    ADD CONSTRAINT booking_services_pkey PRIMARY KEY (booking_id, service_id);


--
-- TOC entry 3393 (class 2606 OID 39342)
-- Name: booking_statuses booking_statuses_pkey; Type: CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.booking_statuses
    ADD CONSTRAINT booking_statuses_pkey PRIMARY KEY (id);


--
-- TOC entry 3401 (class 2606 OID 39386)
-- Name: bookings bookings_pkey; Type: CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.bookings
    ADD CONSTRAINT bookings_pkey PRIMARY KEY (id);


--
-- TOC entry 3387 (class 2606 OID 39315)
-- Name: roles roles_pkey; Type: CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.roles
    ADD CONSTRAINT roles_pkey PRIMARY KEY (id);


--
-- TOC entry 3403 (class 2606 OID 39406)
-- Name: room_amenities room_amenities_pkey; Type: CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.room_amenities
    ADD CONSTRAINT room_amenities_pkey PRIMARY KEY (room_id, amenity_id);


--
-- TOC entry 3389 (class 2606 OID 39324)
-- Name: room_types room_types_pkey; Type: CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.room_types
    ADD CONSTRAINT room_types_pkey PRIMARY KEY (id);


--
-- TOC entry 3397 (class 2606 OID 39365)
-- Name: rooms rooms_pkey; Type: CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.rooms
    ADD CONSTRAINT rooms_pkey PRIMARY KEY (id);


--
-- TOC entry 3395 (class 2606 OID 39351)
-- Name: users users_pkey; Type: CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.users
    ADD CONSTRAINT users_pkey PRIMARY KEY (id);


--
-- TOC entry 3413 (class 2606 OID 39422)
-- Name: booking_services booking_services_booking_id_fkey; Type: FK CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.booking_services
    ADD CONSTRAINT booking_services_booking_id_fkey FOREIGN KEY (booking_id) REFERENCES public8.bookings(id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3414 (class 2606 OID 39427)
-- Name: booking_services booking_services_service_id_fkey; Type: FK CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.booking_services
    ADD CONSTRAINT booking_services_service_id_fkey FOREIGN KEY (service_id) REFERENCES public8.additional_services(id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3408 (class 2606 OID 39387)
-- Name: bookings bookings_client_id_fkey; Type: FK CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.bookings
    ADD CONSTRAINT bookings_client_id_fkey FOREIGN KEY (client_id) REFERENCES public8.users(id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3409 (class 2606 OID 39392)
-- Name: bookings bookings_room_id_fkey; Type: FK CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.bookings
    ADD CONSTRAINT bookings_room_id_fkey FOREIGN KEY (room_id) REFERENCES public8.rooms(id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3410 (class 2606 OID 39397)
-- Name: bookings bookings_status_id_fkey; Type: FK CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.bookings
    ADD CONSTRAINT bookings_status_id_fkey FOREIGN KEY (status_id) REFERENCES public8.booking_statuses(id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3411 (class 2606 OID 39412)
-- Name: room_amenities room_amenities_amenity_id_fkey; Type: FK CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.room_amenities
    ADD CONSTRAINT room_amenities_amenity_id_fkey FOREIGN KEY (amenity_id) REFERENCES public8.amenities(id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3412 (class 2606 OID 39407)
-- Name: room_amenities room_amenities_room_id_fkey; Type: FK CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.room_amenities
    ADD CONSTRAINT room_amenities_room_id_fkey FOREIGN KEY (room_id) REFERENCES public8.rooms(id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3407 (class 2606 OID 39366)
-- Name: rooms rooms_type_id_fkey; Type: FK CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.rooms
    ADD CONSTRAINT rooms_type_id_fkey FOREIGN KEY (type_id) REFERENCES public8.room_types(id) ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 3406 (class 2606 OID 39352)
-- Name: users users_role_id_fkey; Type: FK CONSTRAINT; Schema: public8; Owner: postgres
--

ALTER TABLE ONLY public8.users
    ADD CONSTRAINT users_role_id_fkey FOREIGN KEY (role_id) REFERENCES public8.roles(id) ON UPDATE CASCADE ON DELETE CASCADE;


-- Completed on 2026-05-04 12:38:59

--
-- PostgreSQL database dump complete
--

