-- Схема локальной SQLite. Приложение выполняет её при создании базы.

CREATE TABLE drivers (
    id INTEGER NOT NULL,
    full_name TEXT NOT NULL,
    license_issued_on TEXT NOT NULL,
    CONSTRAINT "PK_drivers" PRIMARY KEY (id)
);

CREATE TABLE manufacturers (
    id INTEGER NOT NULL,
    name TEXT NOT NULL,
    country TEXT NOT NULL,
    CONSTRAINT "PK_manufacturers" PRIMARY KEY (id)
);

CREATE TABLE owners (
    id INTEGER NOT NULL,
    full_name TEXT NOT NULL,
    CONSTRAINT "PK_owners" PRIMARY KEY (id)
);

CREATE TABLE stops (
    id INTEGER NOT NULL,
    name TEXT NOT NULL,
    CONSTRAINT "PK_stops" PRIMARY KEY (id)
);

CREATE TABLE vehicle_models (
    id INTEGER NOT NULL,
    name TEXT NOT NULL,
    manufacturer_id integer NOT NULL,
    CONSTRAINT "PK_vehicle_models" PRIMARY KEY (id),
    CONSTRAINT "FK_vehicle_models_manufacturers_manufacturer_id" FOREIGN KEY (manufacturer_id) REFERENCES manufacturers (id) ON DELETE RESTRICT
);

CREATE TABLE minibuses (
    id INTEGER NOT NULL,
    number TEXT NOT NULL,
    route_number TEXT NOT NULL,
    owner_id integer NOT NULL,
    driver_id integer NOT NULL,
    vehicle_model_id integer NOT NULL,
    production_year integer NOT NULL,
    produced_on TEXT,
    fare INTEGER NOT NULL,
    CONSTRAINT "PK_minibuses" PRIMARY KEY (id),
    CONSTRAINT ck_minibuses_fare CHECK (fare >= 0),
    CONSTRAINT ck_minibuses_numbers CHECK (trim(number) <> '' AND trim(route_number) <> ''),
    CONSTRAINT ck_minibuses_production CHECK (production_year BETWEEN 1 AND 9999 AND (produced_on IS NULL OR CAST(substr(produced_on, 1, 4) AS INTEGER) = production_year)),
    CONSTRAINT "FK_minibuses_drivers_driver_id" FOREIGN KEY (driver_id) REFERENCES drivers (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_minibuses_owners_owner_id" FOREIGN KEY (owner_id) REFERENCES owners (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_minibuses_vehicle_models_vehicle_model_id" FOREIGN KEY (vehicle_model_id) REFERENCES vehicle_models (id) ON DELETE RESTRICT
);

CREATE TABLE routes (
    id INTEGER NOT NULL,
    minibus_id integer NOT NULL,
    direction integer NOT NULL,
    CONSTRAINT "PK_routes" PRIMARY KEY (id),
    CONSTRAINT ck_routes_direction CHECK (direction IN (1, 2)),
    CONSTRAINT "FK_routes_minibuses_minibus_id" FOREIGN KEY (minibus_id) REFERENCES minibuses (id) ON DELETE RESTRICT
);

CREATE TABLE route_stops (
    route_id integer NOT NULL,
    position INTEGER NOT NULL,
    stop_id integer NOT NULL,
    CONSTRAINT "PK_route_stops" PRIMARY KEY (route_id, position),
    CONSTRAINT ck_route_stops_position CHECK (position BETWEEN 1 AND 10),
    CONSTRAINT "FK_route_stops_routes_route_id" FOREIGN KEY (route_id) REFERENCES routes (id) ON DELETE CASCADE,
    CONSTRAINT "FK_route_stops_stops_stop_id" FOREIGN KEY (stop_id) REFERENCES stops (id) ON DELETE RESTRICT
);

CREATE TABLE trips (
    id INTEGER NOT NULL,
    route_id integer NOT NULL,
    service_date TEXT NOT NULL,
    number integer NOT NULL,
    driver_id integer NOT NULL,
    fare INTEGER NOT NULL,
    CONSTRAINT "PK_trips" PRIMARY KEY (id),
    CONSTRAINT ck_trips_fare CHECK (fare >= 0),
    CONSTRAINT ck_trips_number CHECK (number > 0),
    CONSTRAINT "FK_trips_drivers_driver_id" FOREIGN KEY (driver_id) REFERENCES drivers (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_trips_routes_route_id" FOREIGN KEY (route_id) REFERENCES routes (id) ON DELETE RESTRICT
);

CREATE TABLE trip_stops (
    trip_id integer NOT NULL,
    position INTEGER NOT NULL,
    stop_id integer NOT NULL,
    planned_arrival TEXT NOT NULL,
    actual_arrival TEXT,
    boarded_passengers integer,
    CONSTRAINT "PK_trip_stops" PRIMARY KEY (trip_id, position),
    CONSTRAINT ck_trip_stops_boarded CHECK (boarded_passengers >= 0),
    CONSTRAINT ck_trip_stops_position CHECK (position BETWEEN 1 AND 10),
    CONSTRAINT "FK_trip_stops_stops_stop_id" FOREIGN KEY (stop_id) REFERENCES stops (id) ON DELETE RESTRICT,
    CONSTRAINT "FK_trip_stops_trips_trip_id" FOREIGN KEY (trip_id) REFERENCES trips (id) ON DELETE CASCADE
);

CREATE UNIQUE INDEX "IX_manufacturers_name_country" ON manufacturers (name, country);

CREATE INDEX "IX_minibuses_driver_id" ON minibuses (driver_id);

CREATE UNIQUE INDEX "IX_minibuses_number" ON minibuses (number);

CREATE INDEX "IX_minibuses_owner_id" ON minibuses (owner_id);

CREATE UNIQUE INDEX "IX_minibuses_route_number" ON minibuses (route_number);

CREATE INDEX "IX_minibuses_vehicle_model_id" ON minibuses (vehicle_model_id);

CREATE INDEX "IX_route_stops_stop_id" ON route_stops (stop_id);

CREATE UNIQUE INDEX "IX_routes_minibus_id_direction" ON routes (minibus_id, direction);

CREATE INDEX "IX_trip_stops_stop_id" ON trip_stops (stop_id);

CREATE INDEX "IX_trips_driver_id" ON trips (driver_id);

CREATE INDEX "IX_trips_route_id" ON trips (route_id);

CREATE UNIQUE INDEX "IX_trips_service_date_route_id_number" ON trips (service_date, route_id, number);

CREATE UNIQUE INDEX "IX_vehicle_models_manufacturer_id_name" ON vehicle_models (manufacturer_id, name);
