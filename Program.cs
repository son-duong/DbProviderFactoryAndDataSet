using System.Data;
using System.Data.Common;

using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        DbProviderFactories.RegisterFactory(
            "Microsoft.Data.SqlClient",
            SqlClientFactory.Instance);

        string productCode = "P001";

        bool existsInStore1 = CheckProduct("Store1", productCode);
        bool existsInStore2 = CheckProduct("Store2", productCode);

        if (existsInStore1 && existsInStore2)
        {
            Console.WriteLine("Product is available in BOTH stores.");
        }
        else
        {
            Console.WriteLine("Product is NOT available in both stores.");
        }
    }

    static bool CheckProduct(string storeName, string productCode)
    {
        DataSet ds = new();
        DataTable table = new("Products");

        table.Columns.Add("ProductCode");

        if (storeName == "Store1")
        {
            table.Rows.Add("P001");
            table.Rows.Add("P002");
        }
        else
        {
            table.Rows.Add("P001");
            table.Rows.Add("P003");
        }

        ds.Tables.Add(table);

        return ds.Tables[0]
                 .AsEnumerable()
                 .Any(r => r["ProductCode"].ToString() == productCode);
    }
}


