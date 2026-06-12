using System.Data;
using Npgsql;
using RetailPulse.Models;

namespace RetailPulse.Data;

public class OrderRepository
{
    public DataTable GetAllOrders()
    {
        using var conn = DbConnectionFactory.CreateConnection();

        conn.Open();

        string sql =
            "SELECT * FROM orders ORDER BY ordered_at DESC";

        using var da =
            new NpgsqlDataAdapter(sql, conn);

        DataTable dt = new();

        da.Fill(dt);

        return dt;
    }

    public void AddOrder(Order order)
    {
        using var conn =
            DbConnectionFactory.CreateConnection();

        conn.Open();

        string sql = @"
INSERT INTO orders
(
order_id,
platform,
sku,
quantity,
unit_price,
discount_amount,
delivery_fee,
status,
flags,
ordered_at
)
VALUES
(
@orderId,
@platform,
@sku,
@quantity,
@unitPrice,
@discount,
@deliveryFee,
@status,
@flags,
@orderedAt
)";

        using var cmd =
            new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@orderId", order.OrderId);
        cmd.Parameters.AddWithValue("@platform", order.Platform);
        cmd.Parameters.AddWithValue("@sku", order.SKU);
        cmd.Parameters.AddWithValue("@quantity", order.Quantity);
        cmd.Parameters.AddWithValue("@unitPrice", order.UnitPrice);
        cmd.Parameters.AddWithValue("@discount", order.DiscountAmount);
        cmd.Parameters.AddWithValue("@deliveryFee", order.DeliveryFee);
        cmd.Parameters.AddWithValue("@status", order.Status);
        cmd.Parameters.AddWithValue("@flags", order.Flags);
        cmd.Parameters.AddWithValue("@orderedAt", order.OrderedAt);

        cmd.ExecuteNonQuery();
    }
    public Order GetOrderById(string orderId)
    {
        using var conn =
            DbConnectionFactory.CreateConnection();

        conn.Open();

        string sql = @"
SELECT *
FROM orders
WHERE order_id = @orderId";

        using var cmd =
            new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@orderId", orderId);

        using var reader =
            cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Order
            {
                OrderId =
                    reader["order_id"].ToString() ?? "",

                Platform =
                    reader["platform"].ToString() ?? "",

                SKU =
                    reader["sku"].ToString() ?? "",

                Quantity =
                    Convert.ToInt32(reader["quantity"]),

                UnitPrice =
                    Convert.ToDecimal(reader["unit_price"]),

                DiscountAmount =
                    Convert.ToDecimal(reader["discount_amount"]),

                DeliveryFee =
                    Convert.ToDecimal(reader["delivery_fee"]),

                Status =
                    reader["status"].ToString() ?? "",

                Flags =
                    Convert.ToInt32(reader["flags"]),

                OrderedAt =
                    Convert.ToDateTime(reader["ordered_at"])
            };
        }

        throw new Exception(
            $"Order '{orderId}' not found.");
    }
    public void UpdateOrder(Order order)
    {
        using var conn =
            DbConnectionFactory.CreateConnection();

        conn.Open();

        string sql = @"
UPDATE orders
SET
    platform = @platform,
    sku = @sku,
    quantity = @quantity,
    unit_price = @unitPrice,
    discount_amount = @discount,
    delivery_fee = @deliveryFee,
    status = @status,
    flags = @flags,
    ordered_at = @orderedAt
WHERE order_id = @orderId";

        using var cmd =
            new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@orderId", order.OrderId);
        cmd.Parameters.AddWithValue("@platform", order.Platform);
        cmd.Parameters.AddWithValue("@sku", order.SKU);
        cmd.Parameters.AddWithValue("@quantity", order.Quantity);
        cmd.Parameters.AddWithValue("@unitPrice", order.UnitPrice);
        cmd.Parameters.AddWithValue("@discount", order.DiscountAmount);
        cmd.Parameters.AddWithValue("@deliveryFee", order.DeliveryFee);
        cmd.Parameters.AddWithValue("@status", order.Status);
        cmd.Parameters.AddWithValue("@flags", order.Flags);
        cmd.Parameters.AddWithValue("@orderedAt", order.OrderedAt);

        cmd.ExecuteNonQuery();
    }

    public void DeleteOrder(string orderId)
    {
        using var conn =
            DbConnectionFactory.CreateConnection();

        conn.Open();

        string sql =
            "DELETE FROM orders WHERE order_id = @orderId";

        using var cmd =
            new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@orderId", orderId);

        cmd.ExecuteNonQuery();
    }
    public bool OrderExists(string orderId)
    {
        using var conn = DbConnectionFactory.CreateConnection();

        conn.Open();

        string sql =
            "SELECT COUNT(*) FROM orders WHERE order_id=@id";

        using var cmd =
            new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", orderId);

        return (long)cmd.ExecuteScalar() > 0;
    }
}