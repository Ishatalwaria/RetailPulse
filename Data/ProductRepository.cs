using Npgsql;
using RetailPulse.Models;
using System.Data;

namespace RetailPulse.Data
{
    public class ProductRepository
    {
        public DataTable GetAllProducts()
        {
            using var conn = DbConnectionFactory.CreateConnection();

            string sql = @"SELECT
                           product_id,
                           sku,
                           name,
                           category,
                           mrp,
                           cost_price,
                           stock_quantity,
                           reorder_level,
                           is_active
                           FROM products
                           ORDER BY product_id";

            using var da = new NpgsqlDataAdapter(sql, conn);

            DataTable dt = new();
            da.Fill(dt);

            return dt;
        }


        public void AddProduct(Product product)
        {
            using var conn = DbConnectionFactory.CreateConnection();

            conn.Open();

            string sql = @"
    INSERT INTO products
    (
        sku,
        name,
        category,
        mrp,
        cost_price,
        stock_quantity,
        reorder_level,
        is_active
    )
    VALUES
    (
        @sku,
        @name,
        @category,
        @mrp,
        @cost_price,
        @stock_quantity,
        @reorder_level,
        @is_active
    )";

            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@sku", product.SKU);
            cmd.Parameters.AddWithValue("@name", product.Name);
            cmd.Parameters.AddWithValue("@category", product.Category ?? "");
            cmd.Parameters.AddWithValue("@mrp", product.MRP);
            cmd.Parameters.AddWithValue("@cost_price", product.CostPrice);
            cmd.Parameters.AddWithValue("@stock_quantity", product.StockQuantity);
            cmd.Parameters.AddWithValue("@reorder_level", product.ReorderLevel);
            cmd.Parameters.AddWithValue("@is_active", product.IsActive);

            cmd.ExecuteNonQuery();
        }
        public void UpdateProduct(Product product)
        {
            using var conn = DbConnectionFactory.CreateConnection();

            conn.Open();

            string sql = @"
    UPDATE products
    SET
        name=@name,
        category=@category,
        mrp=@mrp,
        cost_price=@costPrice,
        stock_quantity=@stockQty,
        reorder_level=@reorderLevel,
        is_active=@isActive
    WHERE sku=@sku";

            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@sku", product.SKU);
            cmd.Parameters.AddWithValue("@name", product.Name);
            cmd.Parameters.AddWithValue("@category", product.Category);
            cmd.Parameters.AddWithValue("@mrp", product.MRP);
            cmd.Parameters.AddWithValue("@costPrice", product.CostPrice);
            cmd.Parameters.AddWithValue("@stockQty", product.StockQuantity);
            cmd.Parameters.AddWithValue("@reorderLevel", product.ReorderLevel);
            cmd.Parameters.AddWithValue("@isActive", product.IsActive);

            cmd.ExecuteNonQuery();
        }
        public void DeleteProduct(string sku)
        {
            using var conn = DbConnectionFactory.CreateConnection();

            conn.Open();

            string sql = "DELETE FROM products WHERE sku=@sku";

            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@sku", sku);

            cmd.ExecuteNonQuery();
        }
        public List<string> GetPendingOrdersForSku(string sku)
        {
            List<string> orderIds = new();

            using var conn = DbConnectionFactory.CreateConnection();

            conn.Open();

            string sql = @"
        SELECT order_id
        FROM orders
        WHERE sku = @sku
        AND status IN ('pending','processing')";

            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@sku", sku);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                orderIds.Add(reader.GetString(0));
            }

            return orderIds;
        }
        public void DeductStock(string sku, int quantity)
        {
            using var conn =
                DbConnectionFactory.CreateConnection();

            conn.Open();

            string sql = @"
UPDATE products
SET stock_quantity =
    stock_quantity - @qty
WHERE sku = @sku";

            using var cmd =
                new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@qty", quantity);
            cmd.Parameters.AddWithValue("@sku", sku);

            cmd.ExecuteNonQuery();
        }
        public void RestoreStock(string sku, int quantity)
        {
            using var conn =
                DbConnectionFactory.CreateConnection();

            conn.Open();

            string sql = @"
UPDATE products
SET stock_quantity =
    stock_quantity + @qty
WHERE sku = @sku";

            using var cmd =
                new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@qty", quantity);
            cmd.Parameters.AddWithValue("@sku", sku);

            cmd.ExecuteNonQuery();
        }
    }
}