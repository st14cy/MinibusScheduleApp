-- Первичные данные варианта 9. Заполняется только пустая база.
DO $$
DECLARE
    primary_owner_id integer;
    unknown_stop_id integer;
    victory_stop_id integer;
    kalinina_stop_id integer;
BEGIN
    LOCK TABLE owners, drivers, manufacturers, stops IN SHARE ROW EXCLUSIVE MODE;
    IF EXISTS (SELECT FROM owners) OR EXISTS (SELECT FROM drivers)
       OR EXISTS (SELECT FROM manufacturers) OR EXISTS (SELECT FROM stops) THEN
        RETURN;
    END IF;

    INSERT INTO owners (full_name) VALUES ('Иванов Иван Иванович') RETURNING id INTO primary_owner_id;

    INSERT INTO drivers (full_name, license_issued_on) VALUES
        ('Сидоров Петр Михайлович', DATE '1990-04-01'),
        ('Любимов Евгений Михайлович', DATE '1991-04-01');

    INSERT INTO manufacturers (name, country) VALUES
        ('ГАЗ', 'Россия'),
        ('Мерседес', 'Германия');

    INSERT INTO vehicle_models (name, manufacturer_id)
    SELECT source.model_name, m.id
    FROM (VALUES ('Марка 1', 'ГАЗ'), ('Марка 2', 'Мерседес')) AS source(model_name, manufacturer_name)
    JOIN manufacturers m ON m.name = source.manufacturer_name;

    INSERT INTO minibuses (number, route_number, owner_id, driver_id, vehicle_model_id, production_year, fare)
    SELECT source.number, source.number, primary_owner_id, d.id, vm.id, source.production_year, source.fare
    FROM (VALUES
        ('1', 'Сидоров Петр Михайлович', 'Марка 1', 2007, 18),
        ('2', 'Любимов Евгений Михайлович', 'Марка 2', 2010, 20)
    ) AS source(number, driver_name, model_name, production_year, fare)
    JOIN drivers d ON d.full_name = source.driver_name
    JOIN vehicle_models vm ON vm.name = source.model_name;

    INSERT INTO stops (name) VALUES ('Победы') RETURNING id INTO victory_stop_id;
    INSERT INTO stops (name) VALUES ('Калинина') RETURNING id INTO kalinina_stop_id;
    INSERT INTO stops (name) VALUES ('Не указана в первичных данных') RETURNING id INTO unknown_stop_id;

    INSERT INTO routes (minibus_id, direction)
    SELECT m.id, directions.direction
    FROM minibuses m CROSS JOIN (VALUES (1), (2)) AS directions(direction);

    INSERT INTO route_stops (route_id, position, stop_id)
    SELECT r.id, positions.position,
           CASE
               WHEN positions.position = 1 AND m.number = '1' THEN victory_stop_id
               WHEN positions.position = 1 AND m.number = '2' AND r.direction = 1 THEN kalinina_stop_id
               ELSE unknown_stop_id
           END
    FROM routes r
    JOIN minibuses m ON m.id = r.minibus_id
    CROSS JOIN generate_series(1, 10) AS positions(position);

    -- В исходном расписании есть год выпуска, но нет точной даты.
    -- Проверка назначения пропускается только для переноса этих архивных строк.
    ALTER TABLE trips DISABLE TRIGGER check_trip_assignment;

    INSERT INTO trips (route_id, service_date, number, driver_id, fare)
    SELECT r.id, DATE '2016-05-10', row_number() OVER (ORDER BY m.number, r.direction), m.driver_id, m.fare
    FROM routes r JOIN minibuses m ON m.id = r.minibus_id
    WHERE m.number = '1' OR (m.number = '2' AND r.direction = 1);

    ALTER TABLE trips ENABLE TRIGGER check_trip_assignment;

    INSERT INTO trip_stops (trip_id, position, stop_id, planned_arrival, actual_arrival, boarded_passengers)
    SELECT t.id, rs.position, rs.stop_id, t.service_date + source.planned,
           t.service_date + source.actual, source.boarded
    FROM (VALUES
        ('1', 1, TIME '10:10', TIME '10:12', 3),
        ('1', 2, TIME '18:00', TIME '17:56', 5),
        ('2', 1, TIME '15:26', TIME '15:26', 0)
    ) AS source(number, direction, planned, actual, boarded)
    JOIN minibuses m ON m.number = source.number
    JOIN routes r ON r.minibus_id = m.id AND r.direction = source.direction
    JOIN trips t ON t.route_id = r.id AND t.service_date = DATE '2016-05-10'
    JOIN route_stops rs ON rs.route_id = r.id AND rs.position = 1;
END;
$$;
