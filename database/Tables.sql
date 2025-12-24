-- SCHEMA CREATION
CREATE SCHEMA IF NOT EXISTS shops;
CREATE SCHEMA IF NOT EXISTS products;
CREATE SCHEMA IF NOT EXISTS campaigns;

-- TABLE: Shop
CREATE TABLE IF NOT EXISTS shops.shop
(
    shopid UUID PRIMARY KEY,
    shopname VARCHAR(255) NOT NULL,
    shopaddress VARCHAR(500) NOT NULL
);

-- TABLE: Product
CREATE TABLE IF NOT EXISTS products.product
(
    productid UUID PRIMARY KEY,
    shopid UUID NOT NULL,
    name VARCHAR(255) NOT NULL,
    description VARCHAR(1000) NOT NULL,
    price NUMERIC(18,2) NOT NULL,
    quantity INTEGER NOT NULL,
    CONSTRAINT fk_product_shop FOREIGN KEY (shopid)
        REFERENCES shops.shop (shopid)
        ON DELETE CASCADE
);

-- TABLE: ProductVariant
CREATE TABLE IF NOT EXISTS products.productvariant
(
    variantid UUID PRIMARY KEY,
    productid UUID NOT NULL,
    name VARCHAR(255) NOT NULL,
    CONSTRAINT fk_variant_product FOREIGN KEY (productid)
        REFERENCES products.product (productid)
        ON DELETE CASCADE
);

-- TABLE: Campaign
CREATE TABLE IF NOT EXISTS campaigns.campaign
(
    campaignid UUID PRIMARY KEY,
    shopid UUID NOT NULL,
    campaigntitle VARCHAR(255) NOT NULL,
    campaignstartat TIMESTAMP WITHOUT TIME ZONE NOT NULL,
    campaignendat TIMESTAMP WITHOUT TIME ZONE,
    campaignactiontype INTEGER NOT NULL,
    campaignprogress INTEGER NOT NULL,
    discountpercentage NUMERIC(5,2) NOT NULL,
    CONSTRAINT fk_campaign_shop FOREIGN KEY (shopid)
        REFERENCES shops.shop (shopid)
        ON DELETE CASCADE
);


CREATE EXTENSION IF NOT EXISTS pg_trgm;


-- FK join (shop → products)
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_product_shopid
ON products.product (shopid);

-- Composite index for common listing queries
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_product_shop_price
ON products.product (shopid, price);


-- Product → Shop
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_product_shopid
ON products.product (shopid);

-- ProductVariant → Product
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_productvariant_productid
ON products.productvariant (productid);

-- Campaign → Shop (applies to all partitions)
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_campaign_shopid
ON campaigns.campaign (shopid);
