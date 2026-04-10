-- Миграция: Создание таблицы journal_rows
-- Дата: 2026-04-10

-- Создаем таблицу journal_rows если её нет
CREATE TABLE IF NOT EXISTS journal_rows (
    id bigserial PRIMARY KEY,
    code bigint NOT NULL,
    type_code bigint NOT NULL,
    receipt_number bigint NOT NULL,
    product_code bigint,
    nomenclature_name text,
    category_code bigint,
    category_name text,
    emploee_code bigint,
   emploee_name text,
    period timestamp without time zone NOT NULL,
    quantity double precision NOT NULL,
    price double precision NOT NULL,
    discount double precision NOT NULL,
    company_id uuid NOT NULL,
    created_at timestamp without time zone DEFAULT NOW()
);

-- Создаем индекс для часто используемых запросов (без уникальности - данные могут дублироваться)
CREATE INDEX IF NOT EXISTS ix_journal_rows_company_id ON journal_rows (company_id);
CREATE INDEX IF NOT EXISTS ix_journal_rows_period ON journal_rows (period);
CREATE INDEX IF NOT EXISTS ix_journal_rows_receipt_number ON journal_rows (receipt_number);
CREATE INDEX IF NOT EXISTS ix_journal_rows_code ON journal_rows (code);

-- Уникальный индекс (только если нет дубликатов) - оборачиваем в блок
DO $$
BEGIN
    -- Проверяем есть ли дубликаты
    IF NOT EXISTS (
        SELECT 1 FROM journal_rows 
        GROUP BY code, company_id 
        HAVING COUNT(*) > 1
    ) THEN
        -- Создаем уникальный индекс если данных нет или они уникальны
        CREATE UNIQUE INDEX IF NOT EXISTS ix_journal_rows_code_company_id 
        ON journal_rows (code, company_id);
    ELSE
        -- Создаем обычный индекс если есть дубликаты
        CREATE INDEX IF NOT EXISTS ix_journal_rows_code_company_id_nonunique
        ON journal_rows (code, company_id);
    END IF;
END
$$;

-- Добавляем внешний ключ на таблицу companies
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'journal_rows_company_id_fk'
    ) THEN
        ALTER TABLE journal_rows 
        ADD CONSTRAINT journal_rows_company_id_fk 
        FOREIGN KEY (company_id) REFERENCES companies(id);
    END IF;
END
$$;
