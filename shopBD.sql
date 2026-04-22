--
-- PostgreSQL database dump
--

-- Dumped from database version 17.5 (Debian 17.5-1.pgdg120+1)
-- Dumped by pg_dump version 17.5 (Debian 17.5-1.pgdg120+1)

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: public; Type: SCHEMA; Schema: -; Owner: postgres
--

-- *not* creating schema, since initdb creates it


ALTER SCHEMA public OWNER TO postgres;

--
-- Name: SCHEMA public; Type: COMMENT; Schema: -; Owner: postgres
--

COMMENT ON SCHEMA public IS '';


SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: Attribute; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Attribute" (
    attribute_id integer NOT NULL,
    attribute_name character varying(100) NOT NULL,
    unit character varying(50)
);


ALTER TABLE public."Attribute" OWNER TO postgres;

--
-- Name: Attribute_attribute_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Attribute_attribute_id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Attribute_attribute_id_seq" OWNER TO postgres;

--
-- Name: Attribute_attribute_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Attribute_attribute_id_seq" OWNED BY public."Attribute".attribute_id;


--
-- Name: Brand; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Brand" (
    brand_id integer NOT NULL,
    brand_name character varying(100) NOT NULL,
    country character varying(100)
);


ALTER TABLE public."Brand" OWNER TO postgres;

--
-- Name: Brand_brand_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Brand_brand_id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Brand_brand_id_seq" OWNER TO postgres;

--
-- Name: Brand_brand_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Brand_brand_id_seq" OWNED BY public."Brand".brand_id;


--
-- Name: Category; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Category" (
    category_id integer NOT NULL,
    category_name character varying(100) NOT NULL
);


ALTER TABLE public."Category" OWNER TO postgres;

--
-- Name: Category_category_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Category_category_id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Category_category_id_seq" OWNER TO postgres;

--
-- Name: Category_category_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Category_category_id_seq" OWNED BY public."Category".category_id;


--
-- Name: Favorite; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Favorite" (
    user_id integer NOT NULL,
    product_id integer NOT NULL
);


ALTER TABLE public."Favorite" OWNER TO postgres;

--
-- Name: Order; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Order" (
    order_id integer NOT NULL,
    user_id integer NOT NULL,
    status_id integer NOT NULL,
    total_price numeric NOT NULL,
    created_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP
);


ALTER TABLE public."Order" OWNER TO postgres;

--
-- Name: Order_item; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Order_item" (
    order_id integer NOT NULL,
    product_id integer NOT NULL,
    quantity integer NOT NULL,
    price numeric NOT NULL,
    CONSTRAINT order_item_quantity_check CHECK ((quantity > 0))
);


ALTER TABLE public."Order_item" OWNER TO postgres;

--
-- Name: Order_status; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Order_status" (
    status_id integer NOT NULL,
    status_name character varying(50) NOT NULL
);


ALTER TABLE public."Order_status" OWNER TO postgres;

--
-- Name: Product; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Product" (
    product_id integer NOT NULL,
    name character varying(150) NOT NULL,
    description text,
    price numeric NOT NULL,
    brand_id integer,
    category_id integer NOT NULL,
    created_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP
);


ALTER TABLE public."Product" OWNER TO postgres;

--
-- Name: Product_attribute; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Product_attribute" (
    product_id integer NOT NULL,
    attribute_id integer NOT NULL,
    value character varying(100) NOT NULL
);


ALTER TABLE public."Product_attribute" OWNER TO postgres;

--
-- Name: Product_image; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Product_image" (
    image_id integer NOT NULL,
    product_id integer NOT NULL,
    image_url text NOT NULL
);


ALTER TABLE public."Product_image" OWNER TO postgres;

--
-- Name: Product_product_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Product_product_id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Product_product_id_seq" OWNER TO postgres;

--
-- Name: Product_product_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Product_product_id_seq" OWNED BY public."Product".product_id;


--
-- Name: Review; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Review" (
    review_id integer NOT NULL,
    product_id integer NOT NULL,
    user_id integer NOT NULL,
    rating numeric NOT NULL,
    comment text,
    created_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP
);


ALTER TABLE public."Review" OWNER TO postgres;

--
-- Name: Review_review_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Review_review_id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Review_review_id_seq" OWNER TO postgres;

--
-- Name: Review_review_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Review_review_id_seq" OWNED BY public."Review".review_id;


--
-- Name: Role; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Role" (
    role_id integer NOT NULL,
    role_name character varying(50) NOT NULL
);


ALTER TABLE public."Role" OWNER TO postgres;

--
-- Name: Role_role_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Role_role_id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Role_role_id_seq" OWNER TO postgres;

--
-- Name: Role_role_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Role_role_id_seq" OWNED BY public."Role".role_id;


--
-- Name: Stock; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Stock" (
    product_id integer NOT NULL,
    warehouse_id integer NOT NULL,
    quantity integer NOT NULL,
    CONSTRAINT stock_quantity_check CHECK ((quantity >= 0))
);


ALTER TABLE public."Stock" OWNER TO postgres;

--
-- Name: User; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."User" (
    user_id integer NOT NULL,
    email character varying(100) NOT NULL,
    password_hash character varying(255) NOT NULL,
    full_name character varying(150),
    role_id integer NOT NULL,
    created_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP
);


ALTER TABLE public."User" OWNER TO postgres;

--
-- Name: User_user_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."User_user_id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."User_user_id_seq" OWNER TO postgres;

--
-- Name: User_user_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."User_user_id_seq" OWNED BY public."User".user_id;


--
-- Name: Warehouse; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Warehouse" (
    warehouse_id integer NOT NULL,
    name character varying(100) NOT NULL,
    address text
);


ALTER TABLE public."Warehouse" OWNER TO postgres;

--
-- Name: Warehouse_warehouse_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Warehouse_warehouse_id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Warehouse_warehouse_id_seq" OWNER TO postgres;

--
-- Name: Warehouse_warehouse_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Warehouse_warehouse_id_seq" OWNED BY public."Warehouse".warehouse_id;


--
-- Name: order_order_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.order_order_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.order_order_id_seq OWNER TO postgres;

--
-- Name: order_order_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.order_order_id_seq OWNED BY public."Order".order_id;


--
-- Name: order_status_status_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.order_status_status_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.order_status_status_id_seq OWNER TO postgres;

--
-- Name: order_status_status_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.order_status_status_id_seq OWNED BY public."Order_status".status_id;


--
-- Name: product_image_image_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.product_image_image_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.product_image_image_id_seq OWNER TO postgres;

--
-- Name: product_image_image_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.product_image_image_id_seq OWNED BY public."Product_image".image_id;


--
-- Name: Attribute attribute_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Attribute" ALTER COLUMN attribute_id SET DEFAULT nextval('public."Attribute_attribute_id_seq"'::regclass);


--
-- Name: Brand brand_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Brand" ALTER COLUMN brand_id SET DEFAULT nextval('public."Brand_brand_id_seq"'::regclass);


--
-- Name: Category category_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Category" ALTER COLUMN category_id SET DEFAULT nextval('public."Category_category_id_seq"'::regclass);


--
-- Name: Order order_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Order" ALTER COLUMN order_id SET DEFAULT nextval('public.order_order_id_seq'::regclass);


--
-- Name: Order_status status_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Order_status" ALTER COLUMN status_id SET DEFAULT nextval('public.order_status_status_id_seq'::regclass);


--
-- Name: Product product_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Product" ALTER COLUMN product_id SET DEFAULT nextval('public."Product_product_id_seq"'::regclass);


--
-- Name: Product_image image_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Product_image" ALTER COLUMN image_id SET DEFAULT nextval('public.product_image_image_id_seq'::regclass);


--
-- Name: Review review_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Review" ALTER COLUMN review_id SET DEFAULT nextval('public."Review_review_id_seq"'::regclass);


--
-- Name: Role role_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Role" ALTER COLUMN role_id SET DEFAULT nextval('public."Role_role_id_seq"'::regclass);


--
-- Name: User user_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."User" ALTER COLUMN user_id SET DEFAULT nextval('public."User_user_id_seq"'::regclass);


--
-- Name: Warehouse warehouse_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Warehouse" ALTER COLUMN warehouse_id SET DEFAULT nextval('public."Warehouse_warehouse_id_seq"'::regclass);


--
-- Data for Name: Attribute; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Attribute" (attribute_id, attribute_name, unit) FROM stdin;
1	Мощность	Вт
2	Разрешение	px
3	Частота обновления	Гц
4	Объем памяти	ГБ
5	Вес	г
6	Толщина	\N
7	Число портов	\N
\.


--
-- Data for Name: Brand; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Brand" (brand_id, brand_name, country) FROM stdin;
1	Abibas	China
2	LG	South Korea
3	Sony	Japan
4	Dell	USA
5	HP	USA
6	ASUS	Taiwan
7	Bosch	Germany
8	Philips	Netherlands
9	Nintendo	Japan
10	Testers	\N
11	Sansung	\N
12	Samson	\N
\.


--
-- Data for Name: Category; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Category" (category_id, category_name) FROM stdin;
1	Смартфоны
2	Ноутбуки
3	Телевизоры
4	Бытовая техника
5	Аудио техника
6	Игровые консоли
7	Комплектующие ПК
8	Умный дом
9	Аксессуары
\.


--
-- Data for Name: Favorite; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Favorite" (user_id, product_id) FROM stdin;
2	1
2	5
3	7
3	3
3	4
1	2
1	8
1	6
8	1
8	8
5	2
5	6
5	5
5	3
6	7
6	2
6	3
8	2
\.


--
-- Data for Name: Order; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Order" (order_id, user_id, status_id, total_price, created_at) FROM stdin;
1	2	1	80000	2026-03-30 15:08:10.081922
2	3	3	150000	2026-03-30 15:08:10.081922
3	4	4	30000	2026-03-30 15:08:10.081922
4	2	2	70000	2026-03-30 15:08:10.081922
5	2	1	265000	2026-03-31 06:33:16.892717
6	2	1	330000	2026-03-31 06:47:23.464004
7	2	1	140000	2026-03-31 07:01:36.796083
8	8	1	375000	2026-03-31 07:06:20.057934
9	8	1	610000	2026-03-31 07:13:07.502867
10	8	1	385000	2026-03-31 07:24:37.944643
11	8	1	145000	2026-03-31 07:24:52.525509
12	8	1	140000	2026-03-31 07:26:26.670868
13	8	1	435000	2026-03-31 08:54:15.124741
14	7	1	110000	2026-03-31 10:12:59.816784
15	8	1	95000	2026-04-01 06:18:41.528423
16	8	1	120000	2026-04-13 20:39:23.656873
19	8	1	175000	2026-04-15 19:48:51.006597
20	8	1	440000	2026-04-15 19:50:14.189604
21	8	1	1895000	2026-04-15 20:56:46.91713
22	8	1	82602.38	2026-04-15 21:47:35.003704
23	5	1	34678.42	2026-04-15 22:13:56.973763
24	6	1	34678.42	2026-04-16 22:23:32.086836
25	6	1	12876.54	2026-04-16 22:24:49.150818
26	6	1	12876.54	2026-04-16 22:25:09.462765
27	6	1	65397.08	2026-04-16 23:02:03.632623
28	8	1	120000	2026-04-17 06:07:19.911425
\.


--
-- Data for Name: Order_item; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Order_item" (order_id, product_id, quantity, price) FROM stdin;
1	1	1	80000
2	4	1	150000
3	6	1	30000
4	7	1	70000
5	1	1	120000
5	3	1	110000
5	8	1	35000
6	1	1	120000
6	2	1	140000
6	7	1	70000
7	3	1	110000
7	6	1	30000
8	2	1	140000
8	3	1	110000
8	5	1	60000
8	6	1	30000
8	8	1	35000
9	1	1	120000
9	2	1	140000
9	3	1	110000
9	4	1	150000
9	5	1	60000
9	6	1	30000
10	2	1	140000
10	4	1	150000
10	5	1	60000
10	8	1	35000
11	3	1	110000
11	8	1	35000
12	2	1	140000
13	2	1	140000
13	3	1	110000
13	4	1	150000
13	8	1	35000
14	3	1	110000
15	5	1	60000
15	8	1	35000
16	1	1	120000
19	7	2	70000
19	8	1	35000
20	3	4	110000
21	1	1	120000
21	2	3	140000
21	3	2	110000
21	4	5	150000
21	5	3	60000
21	6	1	30000
21	7	2	70000
21	8	1	35000
22	9	3	123
22	10	1	12876.54
22	11	2	34678.42
23	11	1	34678.42
24	11	1	34678.42
25	10	1	12876.54
26	10	1	12876.54
27	12	2	32698.54
28	1	1	120000
\.


--
-- Data for Name: Order_status; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Order_status" (status_id, status_name) FROM stdin;
1	Создан
2	В обработке
3	Отправлен
4	Доставлен
5	Отменён
\.


--
-- Data for Name: Product; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Product" (product_id, name, description, price, brand_id, category_id, created_at) FROM stdin;
1	LG OLED55	OLED телевизор 55 дюймов	120000	4	3	2026-03-30 14:57:12.14567
2	Sony Bravia XR	4K телевизор	140000	5	3	2026-03-30 14:57:12.14567
3	Dell XPS 13	Ультрабук	110000	6	2	2026-03-30 14:57:12.14567
4	ASUS ROG Strix	Игровой ноутбук	150000	8	2	2026-03-30 14:57:12.14567
5	Bosch Serie 6	Стиральная машина	60000	9	4	2026-03-30 14:57:12.14567
6	Sony WH-1000XM5	Наушники с шумоподавлением	30000	5	5	2026-03-30 14:57:12.14567
7	PlayStation 5	Игровая консоль	70000	5	6	2026-03-30 14:57:12.14567
8	Nintendo Switch	Портативная консоль	35000	2	6	2026-03-30 14:57:12.14567
9	Защитное стекло	Стекло	123	1	1	2026-04-16 00:17:18.562894
10	Sansung A322	Телефон от компании Sansung	12876.54	10	1	2026-04-16 00:38:32.203476
11	Sansung B456	Второй телефон от компании Sansung	34678.42	11	1	2026-04-16 00:46:35.915947
12	Samson wex	Крутой телевизор	32698.54	12	3	2026-04-17 01:52:08.202536
\.


--
-- Data for Name: Product_attribute; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Product_attribute" (product_id, attribute_id, value) FROM stdin;
1	2	3840x2160
1	3	120
2	2	3840x2160
2	3	120
3	4	16
3	5	1200
4	4	32
4	5	2500
5	1	2000
6	5	250
7	4	825
8	4	32
10	6	120 см
11	4	1 МБ
11	5	3 кг
11	6	12 см
12	2	1080x1200 
12	5	2 кг
12	7	5
\.


--
-- Data for Name: Product_image; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Product_image" (image_id, product_id, image_url) FROM stdin;
3	3	https://example.com/dell_xps.jpg
4	4	https://example.com/asus_rog.jpg
5	5	https://example.com/bosch.jpg
6	6	https://example.com/sony_headphones.jpg
8	8	https://example.com/switch.jpg
7	7	https://avatars.mds.yandex.net/get-mpic/13072406/2a000001965fc01f2a439f2be6c86db2038d/orig
2	2	Resources/image_tst1.png
1	1	Resources/image_tst1.png
9	10	asd
10	11	asdq
\.


--
-- Data for Name: Review; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Review" (review_id, product_id, user_id, rating, comment, created_at) FROM stdin;
1	1	2	5	Отличный телефон, ya rad	2026-03-30 15:14:41.926003
2	3	3	4	Мощный ноутбук, но шумный(((	2026-03-30 15:14:41.926003
3	6	4	5	Лучшие!!!!!!	2026-03-30 15:14:41.926003
4	7	2	5	PS5 просто огонь :fire: :fire:	2026-03-30 15:14:41.926003
5	5	8	3	крутая штука	2026-03-31 11:54:53.83499
6	4	3	5	ура	2026-03-31 12:00:01.607174
7	3	8	2	крутой ноут	2026-03-31 12:29:59.588229
8	4	8	3	ФФФФФФФФФФФФФФФФ	2026-03-31 12:31:16.705692
9	3	7	3.33	cool	2026-03-31 13:14:26.779808
10	8	8	4.23	фгнаывпфмыирсмяфаы	2026-03-31 22:54:14.390165
11	2	8	5	круто!!!!!!!!	2026-03-31 22:54:37.869276
12	3	8	4.56	ыврпсаыправсрпы	2026-04-01 09:19:00.891721
13	3	8	5	фыв выф	2026-04-08 11:08:25.421922
14	1	8	2	qwe	2026-04-14 00:10:45.693807
15	1	8	1.23	qwe	2026-04-14 00:21:44.286584
16	11	6	4	обожаю их телефоны!!!	2026-04-17 01:11:03.600544
17	12	6	3.22	крутой, но не очень(	2026-04-17 01:53:47.699077
18	1	8	3	ыаыаыва	2026-04-17 09:06:51.668747
\.


--
-- Data for Name: Role; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Role" (role_id, role_name) FROM stdin;
2	Administrator
1	User
\.


--
-- Data for Name: Stock; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Stock" (product_id, warehouse_id, quantity) FROM stdin;
1	1	10
2	1	8
3	1	15
5	1	12
7	1	7
6	2	20
8	2	9
4	2	12
2	3	213
4	1	3456
9	1	12
11	2	1
11	3	0
10	3	1
10	1	0
10	2	0
12	3	1
1	2	19
\.


--
-- Data for Name: User; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."User" (user_id, email, password_hash, full_name, role_id, created_at) FROM stdin;
1	asd@gmail.com	jsdhgf6354	Иванов Филат Ботинкович	1	2026-03-29 23:21:18.407141
2	asd@qwe.fgh	123321123	qwe	1	2026-03-30 00:00:18.69197
3	admin@mail.com	admin123	Администратор	1	2026-03-30 15:07:57.117873
4	user1@mail.com	1234	Иван Иванов	2	2026-03-30 15:07:57.117873
9	asd@mail.ru	123	Патисонов Филат Евпатиевич	1	2026-04-01 00:16:57.86113
7	qwe@asd.as	123	Бакутов Егерь Дмитриевич	2	2026-03-30 15:23:37.348803
10	фыв	123	фывфы	1	2026-04-01 09:19:34.542491
8	123	123	gadem4ikk	1	2026-03-31 10:05:58.342859
5	user2@mail.com	123	Пётр Петров	2	2026-03-30 15:07:57.117873
6	user3@mail.com	1234	Полина Смирнова	2	2026-03-30 15:07:57.117873
\.


--
-- Data for Name: Warehouse; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Warehouse" (warehouse_id, name, address) FROM stdin;
1	Основной склад	Москва, ул. Ленина 1
2	Резервный склад	СПб, Невский 10
3	Третий склад	Якутск, ул. Пекарская 34
\.


--
-- Name: Attribute_attribute_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Attribute_attribute_id_seq"', 7, true);


--
-- Name: Brand_brand_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Brand_brand_id_seq"', 12, true);


--
-- Name: Category_category_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Category_category_id_seq"', 9, true);


--
-- Name: Product_product_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Product_product_id_seq"', 12, true);


--
-- Name: Review_review_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Review_review_id_seq"', 18, true);


--
-- Name: Role_role_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Role_role_id_seq"', 2, true);


--
-- Name: User_user_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."User_user_id_seq"', 10, true);


--
-- Name: Warehouse_warehouse_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Warehouse_warehouse_id_seq"', 3, true);


--
-- Name: order_order_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.order_order_id_seq', 28, true);


--
-- Name: order_status_status_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.order_status_status_id_seq', 5, true);


--
-- Name: product_image_image_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.product_image_image_id_seq', 10, true);


--
-- Name: Attribute Attribute_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Attribute"
    ADD CONSTRAINT "Attribute_pkey" PRIMARY KEY (attribute_id);


--
-- Name: Brand Brand_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Brand"
    ADD CONSTRAINT "Brand_pkey" PRIMARY KEY (brand_id);


--
-- Name: Category Category_category_name_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Category"
    ADD CONSTRAINT "Category_category_name_key" UNIQUE (category_name);


--
-- Name: Category Category_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Category"
    ADD CONSTRAINT "Category_pkey" PRIMARY KEY (category_id);


--
-- Name: Product_attribute Product_attribute_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Product_attribute"
    ADD CONSTRAINT "Product_attribute_pkey" PRIMARY KEY (product_id, attribute_id);


--
-- Name: Product Product_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Product"
    ADD CONSTRAINT "Product_pkey" PRIMARY KEY (product_id);


--
-- Name: Review Review_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Review"
    ADD CONSTRAINT "Review_pkey" PRIMARY KEY (review_id);


--
-- Name: Role Role_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Role"
    ADD CONSTRAINT "Role_pkey" PRIMARY KEY (role_id);


--
-- Name: Role Role_role_name_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Role"
    ADD CONSTRAINT "Role_role_name_key" UNIQUE (role_name);


--
-- Name: User User_email_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."User"
    ADD CONSTRAINT "User_email_key" UNIQUE (email);


--
-- Name: User User_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."User"
    ADD CONSTRAINT "User_pkey" PRIMARY KEY (user_id);


--
-- Name: Warehouse Warehouse_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Warehouse"
    ADD CONSTRAINT "Warehouse_pkey" PRIMARY KEY (warehouse_id);


--
-- Name: Favorite favorite_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Favorite"
    ADD CONSTRAINT favorite_pkey PRIMARY KEY (user_id, product_id);


--
-- Name: Order_item order_item_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Order_item"
    ADD CONSTRAINT order_item_pkey PRIMARY KEY (order_id, product_id);


--
-- Name: Order order_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Order"
    ADD CONSTRAINT order_pkey PRIMARY KEY (order_id);


--
-- Name: Order_status order_status_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Order_status"
    ADD CONSTRAINT order_status_pkey PRIMARY KEY (status_id);


--
-- Name: Product_image product_image_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Product_image"
    ADD CONSTRAINT product_image_pkey PRIMARY KEY (image_id);


--
-- Name: Stock stock_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Stock"
    ADD CONSTRAINT stock_pkey PRIMARY KEY (product_id, warehouse_id);


--
-- Name: Favorite fk_fav_product; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Favorite"
    ADD CONSTRAINT fk_fav_product FOREIGN KEY (product_id) REFERENCES public."Product"(product_id);


--
-- Name: Favorite fk_fav_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Favorite"
    ADD CONSTRAINT fk_fav_user FOREIGN KEY (user_id) REFERENCES public."User"(user_id);


--
-- Name: Product_image fk_image_product; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Product_image"
    ADD CONSTRAINT fk_image_product FOREIGN KEY (product_id) REFERENCES public."Product"(product_id);


--
-- Name: Order_item fk_oi_order; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Order_item"
    ADD CONSTRAINT fk_oi_order FOREIGN KEY (order_id) REFERENCES public."Order"(order_id);


--
-- Name: Order_item fk_oi_product; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Order_item"
    ADD CONSTRAINT fk_oi_product FOREIGN KEY (product_id) REFERENCES public."Product"(product_id);


--
-- Name: Order fk_order_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Order"
    ADD CONSTRAINT fk_order_status FOREIGN KEY (status_id) REFERENCES public."Order_status"(status_id);


--
-- Name: Order fk_order_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Order"
    ADD CONSTRAINT fk_order_user FOREIGN KEY (user_id) REFERENCES public."User"(user_id);


--
-- Name: Product_attribute fk_pa_attribute; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Product_attribute"
    ADD CONSTRAINT fk_pa_attribute FOREIGN KEY (attribute_id) REFERENCES public."Attribute"(attribute_id);


--
-- Name: Product_attribute fk_pa_product; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Product_attribute"
    ADD CONSTRAINT fk_pa_product FOREIGN KEY (product_id) REFERENCES public."Product"(product_id);


--
-- Name: Product fk_product_brand; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Product"
    ADD CONSTRAINT fk_product_brand FOREIGN KEY (brand_id) REFERENCES public."Brand"(brand_id);


--
-- Name: Product fk_product_category; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Product"
    ADD CONSTRAINT fk_product_category FOREIGN KEY (category_id) REFERENCES public."Category"(category_id);


--
-- Name: Review fk_review_product; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Review"
    ADD CONSTRAINT fk_review_product FOREIGN KEY (product_id) REFERENCES public."Product"(product_id);


--
-- Name: Review fk_review_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Review"
    ADD CONSTRAINT fk_review_user FOREIGN KEY (user_id) REFERENCES public."User"(user_id);


--
-- Name: Stock fk_stock_product; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Stock"
    ADD CONSTRAINT fk_stock_product FOREIGN KEY (product_id) REFERENCES public."Product"(product_id);


--
-- Name: Stock fk_stock_warehouse; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Stock"
    ADD CONSTRAINT fk_stock_warehouse FOREIGN KEY (warehouse_id) REFERENCES public."Warehouse"(warehouse_id);


--
-- Name: User fk_user_role; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."User"
    ADD CONSTRAINT fk_user_role FOREIGN KEY (role_id) REFERENCES public."Role"(role_id);


--
-- Name: SCHEMA public; Type: ACL; Schema: -; Owner: postgres
--

REVOKE USAGE ON SCHEMA public FROM PUBLIC;


--
-- PostgreSQL database dump complete
--

