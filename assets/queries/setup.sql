-- Original practice data. Run in a disposable PostgreSQL database/session.

-- Tables use a private schema; SET search_path again in every new session.

CREATE SCHEMA IF NOT EXISTS query_lab;

SET search_path TO query_lab;

CREATE TABLE departments (
  id integer PRIMARY KEY,
  name text NOT NULL
);

INSERT INTO departments VALUES
  (1, 'Engineering'),
  (2, 'Sales'),
  (3, 'HR'),
  (4, 'Support');

CREATE TABLE employees (
  id integer PRIMARY KEY,
  name text NOT NULL,
  department_id integer REFERENCES departments(id),
  salary numeric(12,2) NOT NULL,
  manager_id integer,
  email text,
  hired_on date NOT NULL
);

INSERT INTO employees VALUES
  (1, 'Asha', 1, 120, NULL, 'asha@example.com', '2020-01-01'),
  (2, 'Ben', 1, 100, 1, 'ben@example.com', '2021-02-01'),
  (3, 'Cara', 1, 100, 1, 'cara@example.com', '2022-03-01'),
  (4, 'Dan', 2, 90, NULL, 'dup@example.com', '2020-01-01'),
  (5, 'Eva', 2, 110, 4, 'dup@example.com', '2023-01-01'),
  (6, 'Finn', 3, 70, NULL, NULL, '2022-01-01'),
  (7, 'Gia', NULL, 80, 1, NULL, '2024-01-01'),
  (8, 'Hari', 1, 90, 2, 'hari@example.com', '2024-06-01');

CREATE TABLE customers (
  id integer PRIMARY KEY,
  name text NOT NULL,
  city text NOT NULL
);

INSERT INTO customers VALUES
  (1, 'Ada', 'London'),
  (2, 'Bo', 'London'),
  (3, 'Cy', 'Paris'),
  (4, 'Di', 'Berlin'),
  (5, 'Eli', 'Paris');

CREATE TABLE orders (
  id integer PRIMARY KEY,
  customer_id integer NOT NULL REFERENCES customers(id),
  ordered_on date NOT NULL,
  total numeric(12,2) NOT NULL,
  status text NOT NULL
);

INSERT INTO orders VALUES
  (101, 1, '2026-01-01', 100, 'paid'),
  (102, 1, '2026-01-03', 60, 'paid'),
  (103, 2, '2026-01-03', 200, 'paid'),
  (104, 2, '2026-01-04', 80, 'cancelled'),
  (105, 3, '2026-02-01', 120, 'paid'),
  (106, 3, '2026-02-03', 120, 'paid'),
  (107, 1, '2026-02-03', 40, 'pending'),
  (108, 5, '2026-02-04', 50, 'cancelled');

CREATE TABLE products (
  id integer PRIMARY KEY,
  name text NOT NULL,
  category text NOT NULL,
  price numeric(12,2) NOT NULL
);

INSERT INTO products VALUES
  (1, 'Keyboard', 'Tech', 30),
  (2, 'Book', 'Books', 40),
  (3, 'Monitor', 'Tech', 100),
  (4, 'Bag', 'Other', 50),
  (5, 'Pen', 'Books', 5);

CREATE TABLE order_lines (
  id integer PRIMARY KEY,
  order_id integer NOT NULL REFERENCES orders(id),
  product_id integer NOT NULL REFERENCES products(id),
  quantity integer NOT NULL,
  unit_price numeric(12,2) NOT NULL
);

INSERT INTO order_lines VALUES
  (1, 101, 1, 2, 30),
  (2, 101, 2, 1, 40),
  (3, 102, 1, 2, 30),
  (4, 103, 3, 2, 100),
  (5, 104, 2, 2, 40),
  (6, 105, 2, 3, 40),
  (7, 106, 1, 4, 30),
  (8, 107, 2, 1, 40),
  (9, 108, 4, 1, 50);

CREATE TABLE payments (
  id integer PRIMARY KEY,
  order_id integer NOT NULL REFERENCES orders(id),
  amount numeric(12,2) NOT NULL
);

INSERT INTO payments VALUES
  (1, 101, 60),
  (2, 101, 40),
  (3, 102, 60),
  (4, 103, 200),
  (5, 105, 120),
  (6, 106, 100);

CREATE TABLE logins (
  user_id integer NOT NULL,
  login_on date NOT NULL
);

INSERT INTO logins VALUES
  (1, '2026-01-01'),
  (1, '2026-01-02'),
  (1, '2026-01-03'),
  (1, '2026-01-05'),
  (2, '2026-01-01'),
  (2, '2026-01-03'),
  (2, '2026-01-04'),
  (3, '2026-02-01'),
  (3, '2026-02-02'),
  (3, '2026-02-03'),
  (3, '2026-02-03');

CREATE TABLE subscriptions (
  id integer PRIMARY KEY,
  customer_id integer NOT NULL REFERENCES customers(id),
  starts_on date NOT NULL,
  ends_on date NOT NULL
);

INSERT INTO subscriptions VALUES
  (1, 1, '2026-01-01', '2026-01-05'),
  (2, 1, '2026-01-04', '2026-01-08'),
  (3, 2, '2026-01-01', '2026-01-04'),
  (4, 2, '2026-01-04', '2026-01-06');

CREATE TABLE prospects (
  id integer PRIMARY KEY,
  name text NOT NULL
);

INSERT INTO prospects VALUES
  (2, 'Bo'),
  (3, 'Cy'),
  (6, 'Fay');

CREATE TABLE scores (
  id integer PRIMARY KEY,
  score numeric(12,2)
);

INSERT INTO scores VALUES
  (1, 10),
  (2, NULL),
  (3, 20);

CREATE TABLE profiles (
  id integer PRIMARY KEY,
  payload jsonb NOT NULL
);

INSERT INTO profiles VALUES
  (1, '{"city": "London", "skills": ["C#", "SQL"]}'),
  (2, '{"city": "Paris", "skills": ["SQL", "Angular"]}'),
  (3, '{"city": "London", "skills": []}');

CREATE TABLE assignments (
  label text PRIMARY KEY,
  department_id integer,
  manager_id integer
);

INSERT INTO assignments VALUES
  ('Unassigned', NULL, 1),
  ('Root', 1, NULL),
  ('Team', 1, 1);

CREATE TABLE labels (
  id integer PRIMARY KEY,
  text text
);

INSERT INTO labels VALUES
  (1, 'rate_100%'),
  (2, 'rateX100a'),
  (3, 'RATE_100%'),
  (4, ''),
  (5, NULL),
  (6, '   ');

CREATE TABLE graph_edges (
  parent_id integer NOT NULL,
  child_id integer NOT NULL
);

INSERT INTO graph_edges VALUES
  (1, 2),
  (2, 3),
  (3, 1),
  (2, 4);

CREATE TABLE timestamp_events (
  id integer PRIMARY KEY,
  occurred_at timestamptz NOT NULL
);

INSERT INTO timestamp_events VALUES
  (1, '2026-11-01T05:30:00Z'),
  (2, '2026-11-01T06:30:00Z'),
  (3, '2026-11-02T04:30:00Z'),
  (4, '2026-11-02T05:30:00Z');
