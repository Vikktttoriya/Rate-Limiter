CREATE INDEX IF NOT EXISTS idx_users_name_surname ON public.users(name, surname);
CREATE INDEX IF NOT EXISTS idx_users_age ON public.users(age);