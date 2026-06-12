using Npgsql;

namespace RetailPulse.Data;

public class StockMovementRepository
{
    public bool MovementExists(
        string referenceId,
        string movementType)
    {
        using var conn =
            DbConnectionFactory.CreateConnection();

        conn.Open();

        string sql = @"
SELECT COUNT(*)
FROM stock_movements
WHERE reference_id=@id
AND movement_type=@type";

        using var cmd =
            new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", referenceId);
        cmd.Parameters.AddWithValue("@type", movementType);

        return (long)cmd.ExecuteScalar() > 0;
    }

    public void AddStockMovement(
        string referenceId,
        string sku,
        int quantity,
        string movementType)
    {
        using var conn =
            DbConnectionFactory.CreateConnection();

        conn.Open();

        string sql = @"
INSERT INTO stock_movements
(
    sku,
    movement_type,
    quantity,
    reference_id,
    notes
)
VALUES
(
    @sku,
    @movementType,
    @quantity,
    @referenceId,
    @notes
)";

        using var cmd =
            new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@sku", sku);
        cmd.Parameters.AddWithValue("@movementType", movementType);
        cmd.Parameters.AddWithValue("@quantity", quantity);
        cmd.Parameters.AddWithValue("@referenceId", referenceId);

        cmd.Parameters.AddWithValue(
            "@notes",
            $"Auto generated for order {referenceId}");

        cmd.ExecuteNonQuery();
    }

    public void AddOutwardMovement(
        string orderId,
        string sku,
        int quantity)
    {
        if (!MovementExists(orderId, "outward"))
        {
            AddStockMovement(
                orderId,
                sku,
                quantity,
                "outward");
        }
    }

    public void AddReturnMovement(
        string orderId,
        string sku,
        int quantity)
    {
        if (!MovementExists(orderId, "return"))
        {
            AddStockMovement(
                orderId,
                sku,
                quantity,
                "return");
        }
    }
}