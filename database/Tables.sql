-- ============================
-- SCHEMA CREATION
-- ============================
CREATE SCHEMA IF NOT EXISTS shops;
CREATE SCHEMA IF NOT EXISTS products;
CREATE SCHEMA IF NOT EXISTS campaigns;

-- ============================
-- EXTENSIONS
-- ============================
CREATE EXTENSION IF NOT EXISTS pg_trgm;

-- ============================
-- TABLE: Shop
-- ============================
CREATE TABLE IF NOT EXISTS shops.shop
(
    shopid        UUID PRIMARY KEY,
    shopname      VARCHAR(255) NOT NULL,
    shopaddress   VARCHAR(500) NOT NULL
);

-- ============================
-- TABLE: Product (NO price / quantity)
-- ============================
CREATE TABLE IF NOT EXISTS products.product
(
    productid     UUID PRIMARY KEY,
    shopid        UUID NOT NULL,
    name          VARCHAR(255) NOT NULL,
    description   VARCHAR(1000) NOT NULL,

    CONSTRAINT fk_product_shop
        FOREIGN KEY (shopid)
        REFERENCES shops.shop (shopid)
        ON DELETE CASCADE
);

-- ============================
-- TABLE: ProductVariant (price & quantity live here)
-- ============================
CREATE TABLE IF NOT EXISTS products.productvariant
(
    variantid     UUID PRIMARY KEY,
    productid     UUID NOT NULL,
    name          VARCHAR(255) NOT NULL,
    price         NUMERIC(18,2) NOT NULL,
    quantity      INTEGER NOT NULL,

    CONSTRAINT fk_variant_product
        FOREIGN KEY (productid)
        REFERENCES products.product (productid)
        ON DELETE CASCADE
);

-- ============================
-- TABLE: Campaign
-- ============================
CREATE TABLE IF NOT EXISTS campaigns.campaign
(
    campaignid           UUID PRIMARY KEY,
    shopid               UUID NOT NULL,
    campaigntitle         VARCHAR(255) NOT NULL,
    campaignstartat      TIMESTAMP WITHOUT TIME ZONE NOT NULL,
    campaignendat        TIMESTAMP WITHOUT TIME ZONE,
    campaignactiontype   VARCHAR(50) NOT NULL,
    campaignprogress     VARCHAR(50) NOT NULL,
    discountpercentage   NUMERIC(5,2) NOT NULL,

    CONSTRAINT fk_campaign_shop
        FOREIGN KEY (shopid)
        REFERENCES shops.shop (shopid)
        ON DELETE CASCADE
);

-- ============================
-- INDEXES (optimized, no duplicates)
-- ============================

-- Product → Shop
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_product_shopid
ON products.product (shopid);

-- Variant → Product (hot path for joins)
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_productvariant_productid
ON products.productvariant (productid);

-- Variant pricing queries (filter/sort by price)
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_productvariant_product_price
ON products.productvariant (productid, price);

-- Campaign → Shop
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_campaign_shopid
ON campaigns.campaign (shopid);
