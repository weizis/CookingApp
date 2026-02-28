--
-- PostgreSQL database dump
--

\restrict SzBySqaijINdyfHB5AijnOP8GgEarKMhEh9QZCrIB4wDRpaM8sjtlLvN9hxOWWj

-- Dumped from database version 15.14
-- Dumped by pg_dump version 15.14

-- Started on 2026-02-28 16:30:28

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
-- TOC entry 4 (class 2615 OID 2200)
-- Name: public; Type: SCHEMA; Schema: -; Owner: pg_database_owner
--

CREATE SCHEMA public;


ALTER SCHEMA public OWNER TO pg_database_owner;

--
-- TOC entry 3481 (class 0 OID 0)
-- Dependencies: 4
-- Name: SCHEMA public; Type: COMMENT; Schema: -; Owner: pg_database_owner
--

COMMENT ON SCHEMA public IS 'standard public schema';


--
-- TOC entry 260 (class 1255 OID 18909)
-- Name: add_complete_dish(character varying, character varying, character varying, integer, character varying, character varying); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.add_complete_dish(IN p_dish_name character varying, IN p_type_name character varying, IN p_base_name character varying, IN p_yield integer, IN p_image character varying DEFAULT NULL::character varying, IN p_recipe character varying DEFAULT NULL::character varying)
    LANGUAGE plpgsql
    AS $$
DECLARE
    v_type_id INTEGER;
    v_base_id INTEGER;
    v_dish_id INTEGER;
BEGIN
    -- 1. Добавляем или получаем ID вида блюда
    INSERT INTO type_of_dish (type_of)
    VALUES (p_type_name);
    
    -- Если не вставилось (уже существует), получаем ID
    IF v_type_id IS NULL THEN
        SELECT id_type_of INTO v_type_id
        FROM type_of_dish
        WHERE type_of = p_type_name;
    END IF;
    
    -- 2. Добавляем или получаем ID основы
    INSERT INTO base_of_dish (base)
    VALUES (p_base_name);
  
    IF v_base_id IS NULL THEN
        SELECT id_base INTO v_base_id
        FROM base_of_dish
        WHERE base = p_base_name;
    END IF;
    
    -- 3. Добавляем блюдо
    INSERT INTO dish (dish, type_of, base, yield, dish_image)
    VALUES (p_dish_name, v_type_id, v_base_id, p_yield, p_image)
    RETURNING id_dish INTO v_dish_id;
    
    -- 4. Добавляем рецепт если указан
    IF p_recipe IS NOT NULL THEN
        INSERT INTO recipe (id_dish, recipe)
        VALUES (v_dish_id, p_recipe);
    END IF;
    
   
END;
$$;


ALTER PROCEDURE public.add_complete_dish(IN p_dish_name character varying, IN p_type_name character varying, IN p_base_name character varying, IN p_yield integer, IN p_image character varying, IN p_recipe character varying) OWNER TO postgres;

--
-- TOC entry 244 (class 1255 OID 18907)
-- Name: add_dish_type(character varying); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.add_dish_type(IN p_type_name character varying)
    LANGUAGE plpgsql
    AS $$
BEGIN
    INSERT INTO type_of_dish (type_of)
    VALUES (p_type_name);
    
END;
$$;


ALTER PROCEDURE public.add_dish_type(IN p_type_name character varying) OWNER TO postgres;

--
-- TOC entry 243 (class 1255 OID 18906)
-- Name: add_product(character varying, integer, integer, integer); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.add_product(IN p_product_name character varying, IN p_proteins integer, IN p_fats integer, IN p_carbohydrates integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
    INSERT INTO product (product, proteins, fats, carbohydrates)
    VALUES (p_product_name, p_proteins, p_fats, p_carbohydrates);
    
  
END;
$$;


ALTER PROCEDURE public.add_product(IN p_product_name character varying, IN p_proteins integer, IN p_fats integer, IN p_carbohydrates integer) OWNER TO postgres;

--
-- TOC entry 264 (class 1255 OID 18913)
-- Name: decrease_product_weight(character varying, character varying, integer); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.decrease_product_weight(IN p_dish_name character varying, IN p_product_name character varying, IN p_multiplier integer DEFAULT 2)
    LANGUAGE plpgsql
    AS $$
DECLARE
    v_dish_id INTEGER;
    v_product_id INTEGER;
    v_old_weight INTEGER;
    v_new_weight INTEGER;
BEGIN
    -- Получаем ID блюда
    SELECT id_dish INTO v_dish_id
    FROM dish
    WHERE dish = p_dish_name;
    
    -- Получаем ID продукта
    SELECT id_product INTO v_product_id
    FROM product
    WHERE product = p_product_name;
    
    
    
    -- Получаем текущий вес
    SELECT weight INTO v_old_weight
    FROM content_dish
    WHERE id_dish = v_dish_id
      AND id_product = v_product_id;
    -- Увеличиваем вес
    v_new_weight := GREATEST(1, v_old_weight / p_multiplier);
    
    UPDATE content_dish
    SET weight = v_new_weight
    WHERE id_dish = v_dish_id
      AND id_product = v_product_id;
    
   END;
$$;


ALTER PROCEDURE public.decrease_product_weight(IN p_dish_name character varying, IN p_product_name character varying, IN p_multiplier integer) OWNER TO postgres;

--
-- TOC entry 241 (class 1255 OID 18658)
-- Name: delete_dish(integer); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.delete_dish(IN p_id_dish integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
    DELETE FROM content_dish WHERE id_dish = p_id_dish;
    DELETE FROM dish WHERE id_dish = p_id_dish;
	DELETE FROM recipe WHERE id_dish = p_id_dish;
END;
$$;


ALTER PROCEDURE public.delete_dish(IN p_id_dish integer) OWNER TO postgres;

--
-- TOC entry 261 (class 1255 OID 18910)
-- Name: double_fats(character varying); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.double_fats(IN p_product_name character varying)
    LANGUAGE plpgsql
    AS $$
DECLARE
    v_old_fats INTEGER;
    v_new_fats INTEGER;
BEGIN
    -- Получаем текущее значение жирности
    SELECT fats INTO v_old_fats
    FROM product
    WHERE product = p_product_name;
    
    -- Увеличиваем в 2 раза
    v_new_fats := v_old_fats * 2;
    
    UPDATE product
    SET fats = v_new_fats
    WHERE product = p_product_name;
    
    
END;
$$;


ALTER PROCEDURE public.double_fats(IN p_product_name character varying) OWNER TO postgres;

--
-- TOC entry 246 (class 1255 OID 19019)
-- Name: get_dishes_allergic(character varying[]); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.get_dishes_allergic(product character varying[]) RETURNS TABLE(dish_name character varying)
    LANGUAGE plpgsql
    AS $$
begin
return query
select dish from content_dish c
join product p on c.id_product = p.id_product
join dish d on c.id_dish = d.id_dish
where product = any(product);
end;
$$;


ALTER FUNCTION public.get_dishes_allergic(product character varying[]) OWNER TO postgres;

--
-- TOC entry 245 (class 1255 OID 19018)
-- Name: get_dishes_allergic(character varying); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.get_dishes_allergic(product character varying) RETURNS TABLE(dish character varying)
    LANGUAGE plpgsql
    AS $$
begin
return query
select dish from content_dish
join product p on c.id_product = p.id_product
join dish d on c.id_dish = d.id_dish
where procuct = any(product);
end;
$$;


ALTER FUNCTION public.get_dishes_allergic(product character varying) OWNER TO postgres;

--
-- TOC entry 247 (class 1255 OID 19020)
-- Name: get_dishes_with_allergens(character varying[]); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.get_dishes_with_allergens(allergic_products character varying[]) RETURNS TABLE(dish_name character varying)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
    SELECT DISTINCT d.dish
    FROM dish d
    JOIN content_dish cd ON d.id_dish = cd.id_dish
    JOIN product p ON cd.id_product = p.id_product
    WHERE p.product = ANY(allergic_products);
END;
$$;


ALTER FUNCTION public.get_dishes_with_allergens(allergic_products character varying[]) OWNER TO postgres;

--
-- TOC entry 262 (class 1255 OID 18911)
-- Name: half_fats(character varying); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.half_fats(IN p_product_name character varying)
    LANGUAGE plpgsql
    AS $$
DECLARE
    v_old_fats INTEGER;
    v_new_fats INTEGER;
BEGIN
    -- Получаем текущее значение жирности
    SELECT fats INTO v_old_fats
    FROM product
    WHERE product = p_product_name;
    
    -- Увеличиваем в 2 раза
    v_new_fats := v_old_fats / 2;
    
    UPDATE product
    SET fats = v_new_fats
    WHERE product = p_product_name;
    
    
END;
$$;


ALTER PROCEDURE public.half_fats(IN p_product_name character varying) OWNER TO postgres;

--
-- TOC entry 263 (class 1255 OID 18912)
-- Name: increase_product_weight(character varying, character varying, integer); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.increase_product_weight(IN p_dish_name character varying, IN p_product_name character varying, IN p_multiplier integer DEFAULT 2)
    LANGUAGE plpgsql
    AS $$
DECLARE
    v_dish_id INTEGER;
    v_product_id INTEGER;
    v_old_weight INTEGER;
    v_new_weight INTEGER;
BEGIN
    -- Получаем ID блюда
    SELECT id_dish INTO v_dish_id
    FROM dish
    WHERE dish = p_dish_name;
    
    -- Получаем ID продукта
    SELECT id_product INTO v_product_id
    FROM product
    WHERE product = p_product_name;
    
    
    
    -- Получаем текущий вес
    SELECT weight INTO v_old_weight
    FROM content_dish
    WHERE id_dish = v_dish_id
      AND id_product = v_product_id;
    -- Увеличиваем вес
    v_new_weight := v_old_weight * p_multiplier;
    
    UPDATE content_dish
    SET weight = v_new_weight
    WHERE id_dish = v_dish_id
      AND id_product = v_product_id;
    
   END;
$$;


ALTER PROCEDURE public.increase_product_weight(IN p_dish_name character varying, IN p_product_name character varying, IN p_multiplier integer) OWNER TO postgres;

--
-- TOC entry 248 (class 1255 OID 19417)
-- Name: update_user_profile(integer, character varying, character varying, character varying, character varying, timestamp without time zone); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date timestamp without time zone)
    LANGUAGE plpgsql
    AS $$
begin
    update users
    set
        email = p_email,
        passport_series = p_passport_series,
        passport_number = p_passport_number,
        passport_issued_by = p_passport_issued_by,
        passport_issue_date = p_passport_issue_date
    where id_user = p_user_id;
END;
$$;


ALTER PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date timestamp without time zone) OWNER TO postgres;

--
-- TOC entry 242 (class 1255 OID 19419)
-- Name: update_user_profile(integer, character varying, character varying, character varying, character varying, character varying, character varying, character varying, date); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_patronymic character varying, IN p_address character varying, IN p_phone character varying, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date date)
    LANGUAGE plpgsql
    AS $$
BEGIN
    UPDATE users
    SET
		patronymic = p_patronymic,
		address = p_address,
		phone = p_phone,
        email = p_email,
        passport_series = p_passport_series,
        passport_number = p_passport_number,
        passport_issued_by = p_passport_issued_by,
        passport_issue_date = p_passport_issue_date
    WHERE id_user = p_user_id;
END;
$$;


ALTER PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_patronymic character varying, IN p_address character varying, IN p_phone character varying, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date date) OWNER TO postgres;

--
-- TOC entry 266 (class 1255 OID 19422)
-- Name: update_user_profile(integer, character varying, character varying, character varying, timestamp without time zone, character varying, character varying, character varying, character varying, character varying, character varying, date); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_first_name character varying, IN p_last_name character varying, IN p_patronymic character varying, IN p_date_of_birthday timestamp without time zone, IN p_address character varying, IN p_phone character varying, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date date)
    LANGUAGE plpgsql
    AS $$
BEGIN
    UPDATE users
    SET
		first_name = p_first_name,
        last_name = p_last_name,
		patronymic = p_patronymic,
		date_of_birthday = p_date_of_birthday,
		address = p_address,
		phone = p_phone,
        email = p_email,
        passport_series = p_passport_series,
        passport_number = p_passport_number,
        passport_issued_by = p_passport_issued_by,
        passport_issue_date = COALESCE(p_passport_issue_date, passport_issue_date)
		
    WHERE id_user = p_user_id;
END;
$$;


ALTER PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_first_name character varying, IN p_last_name character varying, IN p_patronymic character varying, IN p_date_of_birthday timestamp without time zone, IN p_address character varying, IN p_phone character varying, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date date) OWNER TO postgres;

--
-- TOC entry 265 (class 1255 OID 19420)
-- Name: update_user_profile(integer, character varying, character varying, character varying, timestamp without time zone, character varying, character varying, character varying, character varying, character varying, character varying, date, text); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_first_name character varying, IN p_last_name character varying, IN p_patronymic character varying, IN p_date_of_birthday timestamp without time zone, IN p_address character varying, IN p_phone character varying, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date date, IN p_password text DEFAULT NULL::text)
    LANGUAGE plpgsql
    AS $$
BEGIN
    UPDATE users
    SET
		first_name = p_first_name,
        last_name = p_last_name,
		patronymic = p_patronymic,
		date_of_birthday = p_date_of_birthday,
		address = p_address,
		phone = p_phone,
        email = p_email,
        passport_series = p_passport_series,
        passport_number = p_passport_number,
        passport_issued_by = p_passport_issued_by,
        passport_issue_date = COALESCE(p_passport_issue_date, passport_issue_date),
		password = COALESCE(p_password, password)
    WHERE id_user = p_user_id;
END;
$$;


ALTER PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_first_name character varying, IN p_last_name character varying, IN p_patronymic character varying, IN p_date_of_birthday timestamp without time zone, IN p_address character varying, IN p_phone character varying, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date date, IN p_password text) OWNER TO postgres;

--
-- TOC entry 267 (class 1255 OID 19424)
-- Name: update_user_profile(integer, character varying, character varying, character varying, timestamp without time zone, character varying, character varying, character varying, character varying, character varying, character varying, date, character varying); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_first_name character varying, IN p_last_name character varying, IN p_patronymic character varying, IN p_date_of_birthday timestamp without time zone, IN p_address character varying, IN p_phone character varying, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date date, IN p_password character varying)
    LANGUAGE plpgsql
    AS $$
BEGIN
    UPDATE users
    SET
		first_name = p_first_name,
        last_name = p_last_name,
		patronymic = p_patronymic,
		date_of_birthday = p_date_of_birthday,
		address = p_address,
		phone = p_phone,
        email = p_email,
        passport_series = p_passport_series,
        passport_number = p_passport_number,
        passport_issued_by = p_passport_issued_by,
        passport_issue_date = COALESCE(p_passport_issue_date, passport_issue_date),
		password = COALESCE(p_password, password)
    WHERE id_user = p_user_id;
END;
$$;


ALTER PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_first_name character varying, IN p_last_name character varying, IN p_patronymic character varying, IN p_date_of_birthday timestamp without time zone, IN p_address character varying, IN p_phone character varying, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date date, IN p_password character varying) OWNER TO postgres;

--
-- TOC entry 268 (class 1255 OID 19425)
-- Name: update_user_profile(integer, character varying, character varying, character varying, timestamp without time zone, character varying, character varying, character varying, character varying, character varying, character varying, timestamp without time zone, character varying); Type: PROCEDURE; Schema: public; Owner: postgres
--

CREATE PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_first_name character varying, IN p_last_name character varying, IN p_patronymic character varying, IN p_date_of_birthday timestamp without time zone, IN p_address character varying, IN p_phone character varying, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date timestamp without time zone, IN p_password character varying)
    LANGUAGE plpgsql
    AS $$
BEGIN
    UPDATE users
    SET
		first_name = p_first_name,
        last_name = p_last_name,
		patronymic = p_patronymic,
		date_of_birthday = p_date_of_birthday,
		address = p_address,
		phone = p_phone,
        email = p_email,
        passport_series = p_passport_series,
        passport_number = p_passport_number,
        passport_issued_by = p_passport_issued_by,
        passport_issue_date = COALESCE(p_passport_issue_date, passport_issue_date),
		password = COALESCE(p_password, password)
    WHERE id_user = p_user_id;
END;
$$;


ALTER PROCEDURE public.update_user_profile(IN p_user_id integer, IN p_first_name character varying, IN p_last_name character varying, IN p_patronymic character varying, IN p_date_of_birthday timestamp without time zone, IN p_address character varying, IN p_phone character varying, IN p_email character varying, IN p_passport_series character varying, IN p_passport_number character varying, IN p_passport_issued_by character varying, IN p_passport_issue_date timestamp without time zone, IN p_password character varying) OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 221 (class 1259 OID 16538)
-- Name: dish; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.dish (
    id_dish integer NOT NULL,
    dish character varying(30),
    type_of integer,
    base integer,
    yield integer,
    dish_image character varying(200)
);


ALTER TABLE public.dish OWNER TO postgres;

--
-- TOC entry 235 (class 1259 OID 16807)
-- Name: average; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.average AS
 SELECT avg(dish.yield) AS avg
   FROM public.dish;


ALTER TABLE public.average OWNER TO postgres;

--
-- TOC entry 217 (class 1259 OID 16524)
-- Name: base_of_dish; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.base_of_dish (
    id_base integer NOT NULL,
    base character varying(10)
);


ALTER TABLE public.base_of_dish OWNER TO postgres;

--
-- TOC entry 216 (class 1259 OID 16523)
-- Name: base_of_dish_id_base_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.base_of_dish_id_base_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.base_of_dish_id_base_seq OWNER TO postgres;

--
-- TOC entry 3482 (class 0 OID 0)
-- Dependencies: 216
-- Name: base_of_dish_id_base_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.base_of_dish_id_base_seq OWNED BY public.base_of_dish.id_base;


--
-- TOC entry 219 (class 1259 OID 16531)
-- Name: product; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.product (
    id_product integer NOT NULL,
    product character varying(100),
    proteins integer,
    fats integer,
    carbohydrates integer
);


ALTER TABLE public.product OWNER TO postgres;

--
-- TOC entry 225 (class 1259 OID 16767)
-- Name: calories; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.calories AS
 SELECT ((((product.proteins)::numeric * 4.1) + ((product.carbohydrates)::numeric * 4.1)) + ((product.fats)::numeric * 9.3)) AS calories
   FROM public.product;


ALTER TABLE public.calories OWNER TO postgres;

--
-- TOC entry 228 (class 1259 OID 16779)
-- Name: carb15; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.carb15 AS
 SELECT product.id_product,
    product.product,
    product.proteins,
    product.fats,
    product.carbohydrates
   FROM public.product
  WHERE (product.carbohydrates < 15);


ALTER TABLE public.carb15 OWNER TO postgres;

--
-- TOC entry 222 (class 1259 OID 16564)
-- Name: content_dish; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.content_dish (
    id_dish integer NOT NULL,
    id_product integer NOT NULL,
    weight integer
);


ALTER TABLE public.content_dish OWNER TO postgres;

--
-- TOC entry 220 (class 1259 OID 16537)
-- Name: dish_id_dish_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.dish_id_dish_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.dish_id_dish_seq OWNER TO postgres;

--
-- TOC entry 3483 (class 0 OID 0)
-- Dependencies: 220
-- Name: dish_id_dish_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.dish_id_dish_seq OWNED BY public.dish.id_dish;


--
-- TOC entry 230 (class 1259 OID 16787)
-- Name: fats; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.fats AS
 SELECT product.product,
    product.fats
   FROM public.product;


ALTER TABLE public.fats OWNER TO postgres;

--
-- TOC entry 229 (class 1259 OID 16783)
-- Name: four_letters; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.four_letters AS
 SELECT product.id_product,
    product.product,
    product.proteins,
    product.fats,
    product.carbohydrates
   FROM public.product
  WHERE (length((product.product)::text) = 4);


ALTER TABLE public.four_letters OWNER TO postgres;

--
-- TOC entry 233 (class 1259 OID 16799)
-- Name: four_seven; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.four_seven AS
 SELECT dish.id_dish,
    dish.dish,
    dish.type_of,
    dish.base,
    dish.yield,
    dish.dish_image
   FROM public.dish
 OFFSET 3
 LIMIT 7;


ALTER TABLE public.four_seven OWNER TO postgres;

--
-- TOC entry 226 (class 1259 OID 16771)
-- Name: from_c; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.from_c AS
 SELECT 'C%'::text AS "?column?"
   FROM public.product;


ALTER TABLE public.from_c OWNER TO postgres;

--
-- TOC entry 227 (class 1259 OID 16775)
-- Name: from_g; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.from_g AS
 SELECT product.id_product,
    product.product,
    product.proteins,
    product.fats,
    product.carbohydrates
   FROM public.product
  WHERE ((product.product)::text ~~ 'G%'::text);


ALTER TABLE public.from_g OWNER TO postgres;

--
-- TOC entry 234 (class 1259 OID 16803)
-- Name: min_max; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.min_max AS
 SELECT min(dish.yield) AS min_wight,
    max(dish.yield) AS max_wight
   FROM public.dish;


ALTER TABLE public.min_max OWNER TO postgres;

--
-- TOC entry 218 (class 1259 OID 16530)
-- Name: product_id_product_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.product_id_product_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.product_id_product_seq OWNER TO postgres;

--
-- TOC entry 3484 (class 0 OID 0)
-- Dependencies: 218
-- Name: product_id_product_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.product_id_product_seq OWNED BY public.product.id_product;


--
-- TOC entry 231 (class 1259 OID 16791)
-- Name: proteins10_50; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.proteins10_50 AS
 SELECT product.id_product,
    product.product,
    product.proteins,
    product.fats,
    product.carbohydrates
   FROM public.product
  WHERE ((product.proteins >= 10) AND (product.proteins <= 50));


ALTER TABLE public.proteins10_50 OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 16751)
-- Name: recipe; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.recipe (
    id_dish integer NOT NULL,
    recipe character varying(1000)
);


ALTER TABLE public.recipe OWNER TO postgres;

--
-- TOC entry 236 (class 1259 OID 16811)
-- Name: record; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.record AS
 SELECT count(*) AS records
   FROM public.content_dish;


ALTER TABLE public.record OWNER TO postgres;

--
-- TOC entry 238 (class 1259 OID 18549)
-- Name: roles; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.roles (
    role_id integer NOT NULL,
    role_name character varying(60)
);


ALTER TABLE public.roles OWNER TO postgres;

--
-- TOC entry 237 (class 1259 OID 18548)
-- Name: roles_role_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.roles_role_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.roles_role_id_seq OWNER TO postgres;

--
-- TOC entry 3485 (class 0 OID 0)
-- Dependencies: 237
-- Name: roles_role_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.roles_role_id_seq OWNED BY public.roles.role_id;


--
-- TOC entry 232 (class 1259 OID 16795)
-- Name: strings7; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.strings7 AS
 SELECT dish.id_dish,
    dish.dish,
    dish.type_of,
    dish.base,
    dish.yield,
    dish.dish_image
   FROM public.dish
 LIMIT 7;


ALTER TABLE public.strings7 OWNER TO postgres;

--
-- TOC entry 215 (class 1259 OID 16517)
-- Name: type_of_dish; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.type_of_dish (
    id_type_of integer NOT NULL,
    type_of character varying(10)
);


ALTER TABLE public.type_of_dish OWNER TO postgres;

--
-- TOC entry 214 (class 1259 OID 16516)
-- Name: type_of_dish_id_type_of_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.type_of_dish_id_type_of_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.type_of_dish_id_type_of_seq OWNER TO postgres;

--
-- TOC entry 3486 (class 0 OID 0)
-- Dependencies: 214
-- Name: type_of_dish_id_type_of_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.type_of_dish_id_type_of_seq OWNED BY public.type_of_dish.id_type_of;


--
-- TOC entry 240 (class 1259 OID 18556)
-- Name: users; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.users (
    id_user integer NOT NULL,
    username character varying(50) NOT NULL,
    password character varying(130) NOT NULL,
    role_id integer DEFAULT 4,
    first_name character varying(100),
    last_name character varying(100),
    patronymic character varying(100),
    date_of_birthday timestamp without time zone,
    phone character varying(20),
    address character varying(200),
    email character varying(255),
    passport_series character varying(10),
    passport_number character varying(10),
    passport_issued_by character varying(255),
    passport_issue_date timestamp without time zone DEFAULT CURRENT_DATE
);


ALTER TABLE public.users OWNER TO postgres;

--
-- TOC entry 239 (class 1259 OID 18555)
-- Name: users_id_user_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.users_id_user_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER TABLE public.users_id_user_seq OWNER TO postgres;

--
-- TOC entry 3487 (class 0 OID 0)
-- Dependencies: 239
-- Name: users_id_user_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.users_id_user_seq OWNED BY public.users.id_user;


--
-- TOC entry 224 (class 1259 OID 16763)
-- Name: watch_all; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.watch_all AS
 SELECT product.id_product,
    product.product,
    product.proteins,
    product.fats,
    product.carbohydrates
   FROM public.product;


ALTER TABLE public.watch_all OWNER TO postgres;

--
-- TOC entry 3276 (class 2604 OID 16527)
-- Name: base_of_dish id_base; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.base_of_dish ALTER COLUMN id_base SET DEFAULT nextval('public.base_of_dish_id_base_seq'::regclass);


--
-- TOC entry 3278 (class 2604 OID 16541)
-- Name: dish id_dish; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dish ALTER COLUMN id_dish SET DEFAULT nextval('public.dish_id_dish_seq'::regclass);


--
-- TOC entry 3277 (class 2604 OID 16534)
-- Name: product id_product; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.product ALTER COLUMN id_product SET DEFAULT nextval('public.product_id_product_seq'::regclass);


--
-- TOC entry 3279 (class 2604 OID 18552)
-- Name: roles role_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.roles ALTER COLUMN role_id SET DEFAULT nextval('public.roles_role_id_seq'::regclass);


--
-- TOC entry 3275 (class 2604 OID 16520)
-- Name: type_of_dish id_type_of; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.type_of_dish ALTER COLUMN id_type_of SET DEFAULT nextval('public.type_of_dish_id_type_of_seq'::regclass);


--
-- TOC entry 3280 (class 2604 OID 18559)
-- Name: users id_user; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users ALTER COLUMN id_user SET DEFAULT nextval('public.users_id_user_seq'::regclass);


--
-- TOC entry 3465 (class 0 OID 16524)
-- Dependencies: 217
-- Data for Name: base_of_dish; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.base_of_dish VALUES (1, 'Ovoschi');
INSERT INTO public.base_of_dish VALUES (2, 'MyaSo');
INSERT INTO public.base_of_dish VALUES (3, 'Riba');
INSERT INTO public.base_of_dish VALUES (4, 'Moloko');
INSERT INTO public.base_of_dish VALUES (5, 'YAyca');
INSERT INTO public.base_of_dish VALUES (6, 'Krupa');
INSERT INTO public.base_of_dish VALUES (7, 'Frukti');
INSERT INTO public.base_of_dish VALUES (8, 'Kofe');
INSERT INTO public.base_of_dish VALUES (9, 'Бисквит');


--
-- TOC entry 3470 (class 0 OID 16564)
-- Dependencies: 222
-- Data for Name: content_dish; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.content_dish VALUES (9, 11, 25);
INSERT INTO public.content_dish VALUES (16, 7, 35);
INSERT INTO public.content_dish VALUES (24, 8, 80);
INSERT INTO public.content_dish VALUES (9, 13, 35);
INSERT INTO public.content_dish VALUES (16, 6, 15);
INSERT INTO public.content_dish VALUES (24, 7, 100);
INSERT INTO public.content_dish VALUES (9, 12, 15);
INSERT INTO public.content_dish VALUES (16, 14, 9);
INSERT INTO public.content_dish VALUES (24, 5, 40);
INSERT INTO public.content_dish VALUES (9, 3, 15);
INSERT INTO public.content_dish VALUES (16, 3, 5);
INSERT INTO public.content_dish VALUES (24, 6, 30);
INSERT INTO public.content_dish VALUES (10, 2, 70);
INSERT INTO public.content_dish VALUES (17, 9, 150);
INSERT INTO public.content_dish VALUES (24, 16, 20);
INSERT INTO public.content_dish VALUES (10, 7, 250);
INSERT INTO public.content_dish VALUES (17, 7, 50);
INSERT INTO public.content_dish VALUES (24, 3, 10);
INSERT INTO public.content_dish VALUES (10, 3, 20);
INSERT INTO public.content_dish VALUES (17, 13, 25);
INSERT INTO public.content_dish VALUES (24, 14, 10);
INSERT INTO public.content_dish VALUES (10, 14, 15);
INSERT INTO public.content_dish VALUES (17, 3, 20);
INSERT INTO public.content_dish VALUES (25, 15, 120);
INSERT INTO public.content_dish VALUES (10, 12, 5);
INSERT INTO public.content_dish VALUES (17, 12, 10);
INSERT INTO public.content_dish VALUES (25, 16, 35);
INSERT INTO public.content_dish VALUES (17, 14, 5);
INSERT INTO public.content_dish VALUES (25, 14, 30);
INSERT INTO public.content_dish VALUES (3, 11, 55);
INSERT INTO public.content_dish VALUES (11, 9, 20);
INSERT INTO public.content_dish VALUES (18, 8, 140);
INSERT INTO public.content_dish VALUES (25, 8, 20);
INSERT INTO public.content_dish VALUES (3, 15, 55);
INSERT INTO public.content_dish VALUES (11, 10, 20);
INSERT INTO public.content_dish VALUES (18, 6, 30);
INSERT INTO public.content_dish VALUES (25, 3, 20);
INSERT INTO public.content_dish VALUES (3, 6, 50);
INSERT INTO public.content_dish VALUES (11, 3, 5);
INSERT INTO public.content_dish VALUES (18, 14, 15);
INSERT INTO public.content_dish VALUES (3, 12, 20);
INSERT INTO public.content_dish VALUES (11, 12, 2);
INSERT INTO public.content_dish VALUES (18, 5, 10);
INSERT INTO public.content_dish VALUES (3, 10, 15);
INSERT INTO public.content_dish VALUES (12, 7, 350);
INSERT INTO public.content_dish VALUES (18, 16, 15);
INSERT INTO public.content_dish VALUES (3, 16, 5);
INSERT INTO public.content_dish VALUES (12, 13, 35);
INSERT INTO public.content_dish VALUES (19, 5, 120);
INSERT INTO public.content_dish VALUES (27, 15, 50);
INSERT INTO public.content_dish VALUES (4, 2, 50);
INSERT INTO public.content_dish VALUES (12, 3, 5);
INSERT INTO public.content_dish VALUES (19, 7, 45);
INSERT INTO public.content_dish VALUES (27, 7, 150);
INSERT INTO public.content_dish VALUES (4, 11, 50);
INSERT INTO public.content_dish VALUES (12, 16, 5);
INSERT INTO public.content_dish VALUES (19, 10, 20);
INSERT INTO public.content_dish VALUES (27, 5, 80);
INSERT INTO public.content_dish VALUES (4, 4, 40);
INSERT INTO public.content_dish VALUES (13, 1, 180);
INSERT INTO public.content_dish VALUES (19, 3, 15);
INSERT INTO public.content_dish VALUES (27, 16, 35);
INSERT INTO public.content_dish VALUES (4, 9, 35);
INSERT INTO public.content_dish VALUES (13, 11, 100);
INSERT INTO public.content_dish VALUES (20, 13, 50);
INSERT INTO public.content_dish VALUES (27, 3, 2);
INSERT INTO public.content_dish VALUES (4, 5, 20);
INSERT INTO public.content_dish VALUES (13, 10, 40);
INSERT INTO public.content_dish VALUES (20, 7, 75);
INSERT INTO public.content_dish VALUES (28, 8, 100);
INSERT INTO public.content_dish VALUES (4, 12, 5);
INSERT INTO public.content_dish VALUES (13, 12, 20);
INSERT INTO public.content_dish VALUES (20, 15, 75);
INSERT INTO public.content_dish VALUES (28, 5, 20);
INSERT INTO public.content_dish VALUES (5, 2, 80);
INSERT INTO public.content_dish VALUES (13, 3, 5);
INSERT INTO public.content_dish VALUES (20, 16, 10);
INSERT INTO public.content_dish VALUES (28, 6, 20);
INSERT INTO public.content_dish VALUES (5, 9, 40);
INSERT INTO public.content_dish VALUES (14, 1, 90);
INSERT INTO public.content_dish VALUES (20, 3, 5);
INSERT INTO public.content_dish VALUES (28, 16, 15);
INSERT INTO public.content_dish VALUES (5, 3, 25);
INSERT INTO public.content_dish VALUES (14, 7, 50);
INSERT INTO public.content_dish VALUES (21, 13, 70);
INSERT INTO public.content_dish VALUES (28, 3, 10);
INSERT INTO public.content_dish VALUES (5, 12, 5);
INSERT INTO public.content_dish VALUES (14, 6, 20);
INSERT INTO public.content_dish VALUES (21, 6, 30);
INSERT INTO public.content_dish VALUES (29, 15, 150);
INSERT INTO public.content_dish VALUES (6, 1, 80);
INSERT INTO public.content_dish VALUES (14, 10, 10);
INSERT INTO public.content_dish VALUES (21, 3, 20);
INSERT INTO public.content_dish VALUES (29, 9, 200);
INSERT INTO public.content_dish VALUES (6, 11, 150);
INSERT INTO public.content_dish VALUES (14, 3, 5);
INSERT INTO public.content_dish VALUES (21, 5, 20);
INSERT INTO public.content_dish VALUES (29, 16, 15);
INSERT INTO public.content_dish VALUES (6, 4, 30);
INSERT INTO public.content_dish VALUES (14, 12, 5);
INSERT INTO public.content_dish VALUES (21, 16, 15);
INSERT INTO public.content_dish VALUES (30, 15, 70);
INSERT INTO public.content_dish VALUES (6, 12, 10);
INSERT INTO public.content_dish VALUES (14, 14, 3);
INSERT INTO public.content_dish VALUES (22, 8, 140);
INSERT INTO public.content_dish VALUES (30, 16, 10);
INSERT INTO public.content_dish VALUES (7, 6, 125);
INSERT INTO public.content_dish VALUES (15, 2, 100);
INSERT INTO public.content_dish VALUES (22, 6, 30);
INSERT INTO public.content_dish VALUES (31, 7, 150);
INSERT INTO public.content_dish VALUES (7, 16, 15);
INSERT INTO public.content_dish VALUES (15, 9, 20);
INSERT INTO public.content_dish VALUES (22, 14, 20);
INSERT INTO public.content_dish VALUES (31, 15, 150);
INSERT INTO public.content_dish VALUES (8, 8, 75);
INSERT INTO public.content_dish VALUES (15, 5, 20);
INSERT INTO public.content_dish VALUES (22, 16, 15);
INSERT INTO public.content_dish VALUES (31, 16, 25);
INSERT INTO public.content_dish VALUES (8, 6, 50);
INSERT INTO public.content_dish VALUES (15, 3, 20);
INSERT INTO public.content_dish VALUES (22, 5, 8);
INSERT INTO public.content_dish VALUES (32, 17, 8);
INSERT INTO public.content_dish VALUES (8, 16, 15);
INSERT INTO public.content_dish VALUES (15, 10, 10);
INSERT INTO public.content_dish VALUES (23, 11, 250);
INSERT INTO public.content_dish VALUES (9, 1, 80);
INSERT INTO public.content_dish VALUES (15, 12, 5);
INSERT INTO public.content_dish VALUES (23, 10, 65);
INSERT INTO public.content_dish VALUES (9, 10, 30);
INSERT INTO public.content_dish VALUES (16, 5, 120);
INSERT INTO public.content_dish VALUES (23, 3, 20);
INSERT INTO public.content_dish VALUES (11, 2, 200);


--
-- TOC entry 3469 (class 0 OID 16538)
-- Dependencies: 221
-- Data for Name: dish; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.dish VALUES (3, 'Salat vitaminniy', 1, 1, 200, NULL);
INSERT INTO public.dish VALUES (4, 'Salat ribniy', 1, 3, 200, NULL);
INSERT INTO public.dish VALUES (5, 'Pashtet iz ribi', 1, 3, 120, NULL);
INSERT INTO public.dish VALUES (6, 'MyaSo S garnirom', 3, 2, 250, NULL);
INSERT INTO public.dish VALUES (7, 'Smetana', 1, 4, 140, NULL);
INSERT INTO public.dish VALUES (10, 'Sup-pure iz ribi', 2, 3, 500, NULL);
INSERT INTO public.dish VALUES (11, 'Uha iz Sudaka', 2, 3, 500, NULL);
INSERT INTO public.dish VALUES (12, 'Sup molochniy', 2, 4, 500, NULL);
INSERT INTO public.dish VALUES (14, 'BeefStroganov', 3, 2, 210, NULL);
INSERT INTO public.dish VALUES (15, 'Sudak po-polSki', 3, 3, 160, NULL);
INSERT INTO public.dish VALUES (16, 'Drachena', 3, 5, 180, NULL);
INSERT INTO public.dish VALUES (17, 'Morkov S riSom', 3, 1, 260, NULL);
INSERT INTO public.dish VALUES (18, 'Sirniki', 3, 4, 220, NULL);
INSERT INTO public.dish VALUES (20, 'Kasha riSovaya', 3, 6, 210, NULL);
INSERT INTO public.dish VALUES (21, 'Puding riSoviy', 3, 6, 160, NULL);
INSERT INTO public.dish VALUES (22, 'Vareniki lenivie', 3, 4, 220, NULL);
INSERT INTO public.dish VALUES (23, 'Pomidori S lukom', 3, 1, 260, NULL);
INSERT INTO public.dish VALUES (24, 'Sufle iz tvoroga', 3, 4, 280, NULL);
INSERT INTO public.dish VALUES (27, 'Sufle yablochnoe', 4, 7, 220, NULL);
INSERT INTO public.dish VALUES (28, 'Krem tvorozhniy', 4, 4, 160, NULL);
INSERT INTO public.dish VALUES (29, '"Utro"', 5, 7, 200, NULL);
INSERT INTO public.dish VALUES (30, 'Kompot', 5, 7, 200, NULL);
INSERT INTO public.dish VALUES (31, 'Molochniy napitok', 5, 4, 200, NULL);
INSERT INTO public.dish VALUES (32, 'Kofe cherniy', 5, 8, 200, NULL);
INSERT INTO public.dish VALUES (8, 'Tvorog', 1, 4, 140, 'творог.jpg');
INSERT INTO public.dish VALUES (9, 'Sup harcho', 2, 2, 500, 'харчо.jpg');
INSERT INTO public.dish VALUES (13, 'BaSturma', 3, 2, 300, 'бастурма.jpg');
INSERT INTO public.dish VALUES (19, 'Omlet S lukom', 3, 5, 200, 'омлет с луком .jpg');
INSERT INTO public.dish VALUES (25, 'Rulet S yablokami', 4, 7, 200, 'рулет с яблоками.jpg');
INSERT INTO public.dish VALUES (75, 'Тирамису', 6, 9, 500, 'tiramisu.jpg');


--
-- TOC entry 3467 (class 0 OID 16531)
-- Dependencies: 219
-- Data for Name: product; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.product VALUES (1, 'Govyadina', 189, 124, 0);
INSERT INTO public.product VALUES (2, 'Sudak', 190, 80, 0);
INSERT INTO public.product VALUES (3, 'Maslo', 60, 825, 90);
INSERT INTO public.product VALUES (4, 'Mayonez', 31, 670, 26);
INSERT INTO public.product VALUES (5, 'Yaica', 127, 115, 7);
INSERT INTO public.product VALUES (7, 'Moloko', 28, 32, 47);
INSERT INTO public.product VALUES (8, 'Tvorog', 167, 90, 13);
INSERT INTO public.product VALUES (9, 'Morkov', 13, 1, 70);
INSERT INTO public.product VALUES (10, 'Luk', 17, 0, 95);
INSERT INTO public.product VALUES (11, 'Pomidori', 6, 0, 42);
INSERT INTO public.product VALUES (12, 'Zelen', 9, 0, 20);
INSERT INTO public.product VALUES (13, 'Ris', 70, 6, 773);
INSERT INTO public.product VALUES (14, 'Myka', 106, 13, 732);
INSERT INTO public.product VALUES (15, 'Yabloki', 4, 0, 113);
INSERT INTO public.product VALUES (16, 'Saxap', 0, 0, 998);
INSERT INTO public.product VALUES (17, 'Kofe', 127, 36, 9);
INSERT INTO public.product VALUES (26, 'Сыр Пармезан', 35, 30, 0);
INSERT INTO public.product VALUES (6, 'Smetana', 26, 300, 28);
INSERT INTO public.product VALUES (27, 'Утка', 40, 25, 40);


--
-- TOC entry 3471 (class 0 OID 16751)
-- Dependencies: 223
-- Data for Name: recipe; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.recipe VALUES (3, 'Зелень ме...');
INSERT INTO public.recipe VALUES (4, 'Вареные р...');
INSERT INTO public.recipe VALUES (5, 'Филе суда...');
INSERT INTO public.recipe VALUES (6, 'Мясо варе...');
INSERT INTO public.recipe VALUES (7, 'Сметану п...');
INSERT INTO public.recipe VALUES (8, 'Протертый ..');
INSERT INTO public.recipe VALUES (9, 'Грудинку ...');
INSERT INTO public.recipe VALUES (11, 'Судак очи...');
INSERT INTO public.recipe VALUES (12, 'Промытый ...');
INSERT INTO public.recipe VALUES (15, 'Подготовл...');
INSERT INTO public.recipe VALUES (16, 'Сырые яйц...');
INSERT INTO public.recipe VALUES (17, 'Нарезать ...');
INSERT INTO public.recipe VALUES (18, 'В протерт...');
INSERT INTO public.recipe VALUES (19, 'К свежим ...');
INSERT INTO public.recipe VALUES (20, 'Рис свари...');
INSERT INTO public.recipe VALUES (21, 'Готовую р...');
INSERT INTO public.recipe VALUES (22, 'В протерт...');
INSERT INTO public.recipe VALUES (23, 'Спассеров...');
INSERT INTO public.recipe VALUES (24, 'В протерт...');
INSERT INTO public.recipe VALUES (25, 'Очистить ...');
INSERT INTO public.recipe VALUES (27, 'Запеченны...');
INSERT INTO public.recipe VALUES (28, 'Яйца разм...');
INSERT INTO public.recipe VALUES (30, 'Яблоки оч...');
INSERT INTO public.recipe VALUES (31, 'Яблоки на...');
INSERT INTO public.recipe VALUES (32, 'Кофеварку ..');
INSERT INTO public.recipe VALUES (14, 'Говядину ...');
INSERT INTO public.recipe VALUES (13, 'Берем мясо говядины...1');
INSERT INTO public.recipe VALUES (10, 'апрыапоноын');
INSERT INTO public.recipe VALUES (75, 'Рецепт тирамису...');


--
-- TOC entry 3473 (class 0 OID 18549)
-- Dependencies: 238
-- Data for Name: roles; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.roles VALUES (1, 'Администратор');
INSERT INTO public.roles VALUES (2, 'Менеджер');
INSERT INTO public.roles VALUES (3, 'Шеф-повар');
INSERT INTO public.roles VALUES (4, 'Повар');


--
-- TOC entry 3463 (class 0 OID 16517)
-- Dependencies: 215
-- Data for Name: type_of_dish; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.type_of_dish VALUES (1, 'Zakyski');
INSERT INTO public.type_of_dish VALUES (2, 'Syp');
INSERT INTO public.type_of_dish VALUES (3, 'Goryachee');
INSERT INTO public.type_of_dish VALUES (4, 'Desert');
INSERT INTO public.type_of_dish VALUES (5, 'Napitok');
INSERT INTO public.type_of_dish VALUES (6, 'Десерт');
INSERT INTO public.type_of_dish VALUES (7, 'Salad');
INSERT INTO public.type_of_dish VALUES (8, 'Десерт');


--
-- TOC entry 3475 (class 0 OID 18556)
-- Dependencies: 240
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.users VALUES (51, 'weizis', '5f9d0fe1a81c4a9d002f395fbe118901398137613e0cb8bf901bb9acc85014a09d424a26905ffc7c56f90e6b527516070bfc20147aa0133b783123aa2ff74e0b', 3, 'Михеева', 'Анастасия', 'Викторовна', '2007-08-28 00:00:00', '88005553535', 'СПб', 'mikheeva8125@mail.ru', '324234234', '23324234', 'мвд', '2025-07-24 00:00:00');
INSERT INTO public.users VALUES (53, 'test', 'ee15d59aed2969f862018f0e273c2dddcda1a8c28cd03d2bccf48a2fabaa1da87d2b0bb72482116fe22953751060d00e466a4bc36f0e6435f41441416c880e7b', 3, 'Тестовый', 'Пользователь', '', '2026-02-12 01:09:09.809514', '', '', 'mikheeva8125@mail.ru', NULL, NULL, NULL, '2026-02-12 00:00:00');
INSERT INTO public.users VALUES (2, 'GK', 'b69b345840b1593314986f7ad32825ab67ed4e8990b4504157f73b6b712f42e38ae48a8f7c703a3a54bf8351a5e5ba6e041e2444196a9528187eaa703af0d693', 1, 'Геннадий', 'Крокодилов', 'Иванович', '1999-02-02 00:00:00', '88005553535', 'Санкт-Петербург', 'fsdfd@mail', '45745', '', '', '2026-02-11 00:00:00');
INSERT INTO public.users VALUES (54, 'octbrr228', 'dcbb031cf9f2623b52afae7fcd30e031e78c53e6563e544b2b647768dbb47844bea049acaf8822e8926f3060069e7438852410e171b4af703b214a8bdb70e212', 3, 'Екатерина', 'Чумакова', '', '2026-02-13 19:07:43.957061', '', '', 'katya0710s@gmail.com', NULL, NULL, NULL, '2026-02-13 00:00:00');
INSERT INTO public.users VALUES (3, 'AI', 'e09cc2272237ec8c6e7bfdafc39b2b4e88d7e33e44a4c7ffacfea6ade0c961258896c08f118c1b891170affc77406f19fc5ccc7e326a80aa54187f97fa4cc3a8', 2, 'Андрей', 'Иванов', 'Сидорович', '2001-03-20 00:00:00', '9111234565', 'СПб', NULL, NULL, NULL, NULL, NULL);
INSERT INTO public.users VALUES (4, 'KP', 'feb13f2bbea8580b6c840b1868b987411852cb9b203afcd787a807bf4f06a7a518c91f30a3579c99b2af384e1d1a627b2267cb558357a0da17523b1370c8eb26', 3, 'Клавдий', 'Плюшкин', 'Андреевич', '2000-05-25 00:00:00', '9817854261', 'СПб', NULL, NULL, NULL, NULL, NULL);
INSERT INTO public.users VALUES (49, 'login', 'a01bbac84d437b963d8f3b117b875062752df724870f50dd07c1d6b72fcf57b24154a06f4a1bea0ab2e16dd4c72464e695f6e8acfa4530747e2ae1115377503e', 3, 'шоквао', 'дкавадо', '', '2026-01-15 21:42:16.649897', 'sdfsdf', 'sfdfsd', 'dsfdf@mail.ru', '234234', '234343', '', NULL);
INSERT INTO public.users VALUES (52, 'lala', 'f29aeb4b871fa1438dae1c59de247c41ecd3c31b64c53e2cf7c86d3e3e84175f2d5a0febc306a65106e72699ef2f1a5df8cd1eee0f9b062c2a59dbb74bc9383b', 3, 'sdfsdf', 'sdfsdf', '', '2026-02-11 15:37:47.024944', '', '', 'mikheeva8125@mail.ru', NULL, NULL, NULL, NULL);


--
-- TOC entry 3488 (class 0 OID 0)
-- Dependencies: 216
-- Name: base_of_dish_id_base_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.base_of_dish_id_base_seq', 9, true);


--
-- TOC entry 3489 (class 0 OID 0)
-- Dependencies: 220
-- Name: dish_id_dish_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.dish_id_dish_seq', 75, true);


--
-- TOC entry 3490 (class 0 OID 0)
-- Dependencies: 218
-- Name: product_id_product_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.product_id_product_seq', 28, true);


--
-- TOC entry 3491 (class 0 OID 0)
-- Dependencies: 237
-- Name: roles_role_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.roles_role_id_seq', 1, false);


--
-- TOC entry 3492 (class 0 OID 0)
-- Dependencies: 214
-- Name: type_of_dish_id_type_of_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.type_of_dish_id_type_of_seq', 8, true);


--
-- TOC entry 3493 (class 0 OID 0)
-- Dependencies: 239
-- Name: users_id_user_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.users_id_user_seq', 54, true);


--
-- TOC entry 3286 (class 2606 OID 16529)
-- Name: base_of_dish base_of_dish_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.base_of_dish
    ADD CONSTRAINT base_of_dish_pkey PRIMARY KEY (id_base);


--
-- TOC entry 3292 (class 2606 OID 16568)
-- Name: content_dish content_dish_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.content_dish
    ADD CONSTRAINT content_dish_pkey PRIMARY KEY (id_dish, id_product);


--
-- TOC entry 3290 (class 2606 OID 16543)
-- Name: dish dish_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dish
    ADD CONSTRAINT dish_pkey PRIMARY KEY (id_dish);


--
-- TOC entry 3288 (class 2606 OID 16536)
-- Name: product product_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.product
    ADD CONSTRAINT product_pkey PRIMARY KEY (id_product);


--
-- TOC entry 3294 (class 2606 OID 16757)
-- Name: recipe recipe_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.recipe
    ADD CONSTRAINT recipe_pkey PRIMARY KEY (id_dish);


--
-- TOC entry 3296 (class 2606 OID 18554)
-- Name: roles roles_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.roles
    ADD CONSTRAINT roles_pkey PRIMARY KEY (role_id);


--
-- TOC entry 3284 (class 2606 OID 16522)
-- Name: type_of_dish type_of_dish_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.type_of_dish
    ADD CONSTRAINT type_of_dish_pkey PRIMARY KEY (id_type_of);


--
-- TOC entry 3298 (class 2606 OID 18562)
-- Name: users users_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_pkey PRIMARY KEY (id_user);


--
-- TOC entry 3300 (class 2606 OID 18564)
-- Name: users users_username_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_username_key UNIQUE (username);


--
-- TOC entry 3303 (class 2606 OID 16569)
-- Name: content_dish content_dish_id_dish_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.content_dish
    ADD CONSTRAINT content_dish_id_dish_fkey FOREIGN KEY (id_dish) REFERENCES public.dish(id_dish);


--
-- TOC entry 3304 (class 2606 OID 16574)
-- Name: content_dish content_dish_id_product_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.content_dish
    ADD CONSTRAINT content_dish_id_product_fkey FOREIGN KEY (id_product) REFERENCES public.product(id_product);


--
-- TOC entry 3301 (class 2606 OID 16549)
-- Name: dish dish_base_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dish
    ADD CONSTRAINT dish_base_fkey FOREIGN KEY (base) REFERENCES public.base_of_dish(id_base);


--
-- TOC entry 3302 (class 2606 OID 16544)
-- Name: dish dish_type_of_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dish
    ADD CONSTRAINT dish_type_of_fkey FOREIGN KEY (type_of) REFERENCES public.type_of_dish(id_type_of);


--
-- TOC entry 3305 (class 2606 OID 16758)
-- Name: recipe fk_recipe_dish; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.recipe
    ADD CONSTRAINT fk_recipe_dish FOREIGN KEY (id_dish) REFERENCES public.dish(id_dish) ON DELETE CASCADE;


--
-- TOC entry 3306 (class 2606 OID 18565)
-- Name: users users_role_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_role_id_fkey FOREIGN KEY (role_id) REFERENCES public.roles(role_id);


-- Completed on 2026-02-28 16:30:29

--
-- PostgreSQL database dump complete
--

\unrestrict SzBySqaijINdyfHB5AijnOP8GgEarKMhEh9QZCrIB4wDRpaM8sjtlLvN9hxOWWj

