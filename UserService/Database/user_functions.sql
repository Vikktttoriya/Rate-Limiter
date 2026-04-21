CREATE OR REPLACE FUNCTION public.create_user(
    p_login VARCHAR(50),
    p_password VARCHAR(255),
    p_name VARCHAR(100),
    p_surname VARCHAR(100),
    p_age INTEGER
)
RETURNS TABLE(
    id INTEGER,   
    login VARCHAR(50),
    password VARCHAR(255),
    name VARCHAR(100),
    surname VARCHAR(100),
    age INTEGER
)
LANGUAGE plpgsql
AS $$
BEGIN
RETURN QUERY
    INSERT INTO public.users as u (login, password, name, surname, age)
    VALUES (p_login, p_password, p_name, p_surname, p_age)
    RETURNING u.id, u.login, u.password, u.name, u.surname, u.age;
END;
$$;




CREATE FUNCTION public.delete_user(
    p_id INTEGER
)
    RETURNS BOOLEAN
    LANGUAGE plpgsql
AS $$
DECLARE
rows_deleted INTEGER;
BEGIN
DELETE
FROM public.users
WHERE id = p_id;
GET DIAGNOSTICS rows_deleted = ROW_COUNT;
RETURN rows_deleted > 0;
END;
$$;




CREATE OR REPLACE FUNCTION public.get_user_by_id(
    u_id INTEGER
)
    RETURNS TABLE(
                     id INTEGER,
                     login VARCHAR(50),
                     password VARCHAR(255),
                     name VARCHAR(100),
                     surname VARCHAR(100),
                     age INTEGER
                 )
    LANGUAGE plpgsql
AS $$
BEGIN
RETURN QUERY
SELECT t.id,
       t.login,
       t.password,
       t.name,
       t.surname,
       t.age
FROM public.users t
WHERE t.id = u_id;

RETURN;
END;
$$;




CREATE OR REPLACE FUNCTION public.get_user_by_name(
    u_name VARCHAR(100),
    u_surname VARCHAR(100)
)
    RETURNS TABLE(
                     id INTEGER,
                     login VARCHAR(50),
                     password VARCHAR(255),
                     name VARCHAR(100),
                     surname VARCHAR(100),
                     age INTEGER
                 )
    LANGUAGE plpgsql
AS $$
BEGIN
RETURN QUERY
SELECT t.id,
       t.login,
       t.password,
       t.name,
       t.surname,
       t.age
FROM public.users t
WHERE t.name = u_name AND t.surname = u_surname;

RETURN;
END;
$$;




CREATE OR REPLACE FUNCTION public.update_user(
    user_id INTEGER,   
    user_password  VARCHAR(255),
    user_name  VARCHAR(100),
    user_surname VARCHAR(100),
    user_age INTEGER
)
RETURNS TABLE(
    id INTEGER,   
    login VARCHAR(50),
    password VARCHAR(255),
    name VARCHAR(100),
    surname VARCHAR(100),
    age INTEGER
)

LANGUAGE plpgsql
AS $$
BEGIN

UPDATE public.users u
SET
    name = COALESCE(user_name, u.name),
    surname = COALESCE(user_surname, u.surname),
    age = COALESCE(user_age, u.age),
    password = COALESCE(user_password, u.password)
WHERE u.id = user_id;

RETURN QUERY
SELECT t.id,
       t.login,
       t.password,
       t.name,
       t.surname,
       t.age
FROM public.users t
WHERE t.id = user_id;

RETURN;
END;
$$;




CREATE OR REPLACE FUNCTION public.exists_by_id(p_id INTEGER)
RETURNS BOOLEAN
LANGUAGE SQL
AS $$
SELECT EXISTS (
    SELECT 1
    FROM public.users u
    WHERE u.id = p_id
);
$$;


CREATE OR REPLACE FUNCTION public.exists_by_login(p_login VARCHAR(50))
RETURNS BOOLEAN
LANGUAGE SQL
AS $$
SELECT EXISTS (
    SELECT 1
    FROM public.users u
    WHERE u.login = p_login
);
$$;