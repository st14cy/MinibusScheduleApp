CREATE OR REPLACE FUNCTION set_record_timestamps() RETURNS trigger
LANGUAGE plpgsql AS $$
BEGIN
    IF NEW.deleted_at IS NOT DISTINCT FROM OLD.deleted_at THEN
        NEW.updated_at := CURRENT_TIMESTAMP;
    END IF;
    RETURN NEW;
END;
$$;

DO $$
<<set_history>>
DECLARE
    table_name text;
BEGIN
    FOREACH table_name IN ARRAY ARRAY['owners','drivers','manufacturers','vehicle_models',
        'stops','minibuses','routes','route_stops','trips','trip_stops']
    LOOP
        IF NOT EXISTS (SELECT FROM information_schema.columns WHERE
            table_schema = 'public' AND columns.table_name = set_history.table_name AND column_name = 'created_at') THEN
            EXECUTE format('ALTER TABLE %I ADD COLUMN created_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
                ADD COLUMN updated_at timestamptz, ADD COLUMN deleted_at timestamptz', table_name);
            EXECUTE format('CREATE TRIGGER set_record_timestamps BEFORE UPDATE ON %I
                FOR EACH ROW EXECUTE FUNCTION set_record_timestamps()', table_name);
        END IF;
    END LOOP;
END;
$$;

DO $$
BEGIN
    IF to_regclass('public.ux_trips_service_date_number_active') IS NULL THEN
        WITH numbered AS (
            SELECT id, service_date, row_number() OVER (PARTITION BY service_date, number ORDER BY id) AS occurrence,
                   max(number) OVER (PARTITION BY service_date) AS max_number
            FROM trips WHERE deleted_at IS NULL
        ), duplicates AS (
            SELECT id, max_number + row_number() OVER (PARTITION BY service_date ORDER BY id) AS new_number
            FROM numbered WHERE occurrence > 1
        )
        UPDATE trips SET number = duplicates.new_number FROM duplicates WHERE trips.id = duplicates.id;
        DROP INDEX IF EXISTS "IX_trips_service_date_route_id_number";
        CREATE UNIQUE INDEX ux_trips_service_date_number_active
            ON trips (service_date, number) WHERE deleted_at IS NULL;
    END IF;
END;
$$;
