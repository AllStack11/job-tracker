\set ON_ERROR_STOP on

-- Keep extension activation in the application's future migrations.
BEGIN;
CREATE EXTENSION IF NOT EXISTS vector;

DO $$
BEGIN
    IF ('[1,2]'::vector <-> '[4,6]'::vector) IS DISTINCT FROM 5.0 THEN
        RAISE EXCEPTION 'Expected pgvector Euclidean distance to equal 5';
    END IF;
END;
$$;

ROLLBACK;
