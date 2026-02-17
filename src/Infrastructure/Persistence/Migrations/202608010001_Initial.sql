-- Example baseline migration for PostgreSQL
CREATE TABLE tenants (
    id uuid PRIMARY KEY,
    slug varchar(128) NOT NULL UNIQUE,
    name varchar(256) NOT NULL,
    tier varchar(32) NOT NULL,
    model_name varchar(128) NOT NULL,
    temperature numeric(4,2) NOT NULL,
    max_tokens int NOT NULL,
    monthly_token_limit int NOT NULL,
    monthly_tokens_consumed int NOT NULL DEFAULT 0,
    monthly_requests_consumed int NOT NULL DEFAULT 0
);

CREATE TABLE usage_records (
    id uuid PRIMARY KEY,
    tenant_id uuid NOT NULL,
    user_id uuid NULL,
    operation varchar(100) NOT NULL,
    tokens int NOT NULL,
    simulated_cost numeric(18,6) NOT NULL,
    created_at_utc timestamp with time zone NOT NULL,
    CONSTRAINT fk_usage_tenant FOREIGN KEY (tenant_id) REFERENCES tenants(id)
);
CREATE INDEX ix_usage_records_tenant_created ON usage_records (tenant_id, created_at_utc);

CREATE TABLE webhook_subscriptions (
    id uuid PRIMARY KEY,
    tenant_id uuid NOT NULL,
    endpoint text NOT NULL,
    secret varchar(256) NOT NULL,
    is_enabled boolean NOT NULL,
    events_json text NULL,
    CONSTRAINT fk_webhook_sub_tenant FOREIGN KEY (tenant_id) REFERENCES tenants(id)
);

CREATE TABLE webhook_events (
    id uuid PRIMARY KEY,
    tenant_id uuid NOT NULL,
    event_type varchar(100) NOT NULL,
    payload text NOT NULL,
    status varchar(32) NOT NULL,
    attempt_count int NOT NULL DEFAULT 0,
    created_at_utc timestamp with time zone NOT NULL,
    last_attempt_at_utc timestamp with time zone NULL,
    CONSTRAINT fk_webhook_evt_tenant FOREIGN KEY (tenant_id) REFERENCES tenants(id)
);
CREATE INDEX ix_webhook_events_status_created ON webhook_events (status, created_at_utc);
