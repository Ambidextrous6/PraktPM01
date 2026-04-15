using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using PartnerApp.Models;

namespace PartnerApp.Data
{
    public class DatabaseContext
    {
        private string connectionString = @"Server=MAIBENBEN-PC\SQLEXPRESS;Database=Pract2;Integrated Security=True;TrustServerCertificate=True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // ==================== АВТОРИЗАЦИЯ ====================

        public Partner AuthenticatePartner(string login, string password)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Partner WHERE (INN = @login OR Email = @login) AND Password = @password";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Partner partner = new Partner();
                                partner.ID = reader.GetInt32(0);
                                partner.TypeID = reader.GetInt32(1);
                                partner.Name = reader.GetString(2);
                                partner.INN = reader.GetString(3);

                                if (reader.IsDBNull(4))
                                    partner.DirectorName = null;
                                else
                                    partner.DirectorName = reader.GetString(4);

                                if (reader.IsDBNull(5))
                                    partner.Phone = null;
                                else
                                    partner.Phone = reader.GetString(5);

                                if (reader.IsDBNull(6))
                                    partner.Email = null;
                                else
                                    partner.Email = reader.GetString(6);

                                if (reader.IsDBNull(7))
                                    partner.Rating = null;
                                else
                                    partner.Rating = reader.GetDecimal(7);

                                if (reader.IsDBNull(8))
                                    partner.PartnerType = null;
                                else
                                    partner.PartnerType = reader.GetString(8);

                                if (reader.IsDBNull(9))
                                    partner.Password = null;
                                else
                                    partner.Password = reader.GetString(9);

                                return partner;
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка авторизации: {ex.Message}");
                return null;
            }
        }

        // ==================== ПАРТНЕРЫ ====================

        public List<Partner> GetAllPartners()
        {
            List<Partner> partners = new List<Partner>();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Partner ORDER BY Name";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Partner partner = new Partner();
                            partner.ID = reader.GetInt32(0);
                            partner.TypeID = reader.GetInt32(1);
                            partner.Name = reader.GetString(2);
                            partner.INN = reader.GetString(3);

                            if (reader.IsDBNull(4))
                                partner.DirectorName = null;
                            else
                                partner.DirectorName = reader.GetString(4);

                            if (reader.IsDBNull(5))
                                partner.Phone = null;
                            else
                                partner.Phone = reader.GetString(5);

                            if (reader.IsDBNull(6))
                                partner.Email = null;
                            else
                                partner.Email = reader.GetString(6);

                            if (reader.IsDBNull(7))
                                partner.Rating = null;
                            else
                                partner.Rating = reader.GetDecimal(7);

                            if (reader.IsDBNull(8))
                                partner.PartnerType = null;
                            else
                                partner.PartnerType = reader.GetString(8);

                            if (reader.IsDBNull(9))
                                partner.Password = null;
                            else
                                partner.Password = reader.GetString(9);

                            partners.Add(partner);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка получения партнеров: {ex.Message}");
            }
            return partners;
        }

        public bool SavePartner(Partner partner)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query;
                    if (partner.ID == 0)
                    {
                        query = @"INSERT INTO Partner (TypeID, Name, INN, DirectorName, Phone, Email, Rating, PartnerType) 
                                  VALUES (@TypeID, @Name, @INN, @DirectorName, @Phone, @Email, @Rating, @PartnerType)";
                    }
                    else
                    {
                        query = @"UPDATE Partner SET TypeID = @TypeID, Name = @Name, INN = @INN, 
                                  DirectorName = @DirectorName, Phone = @Phone, Email = @Email, 
                                  Rating = @Rating, PartnerType = @PartnerType WHERE ID = @ID";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (partner.ID != 0)
                            cmd.Parameters.AddWithValue("@ID", partner.ID);
                        cmd.Parameters.AddWithValue("@TypeID", partner.TypeID);
                        cmd.Parameters.AddWithValue("@Name", partner.Name);
                        cmd.Parameters.AddWithValue("@INN", partner.INN);

                        if (string.IsNullOrEmpty(partner.DirectorName))
                            cmd.Parameters.AddWithValue("@DirectorName", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@DirectorName", partner.DirectorName);

                        if (string.IsNullOrEmpty(partner.Phone))
                            cmd.Parameters.AddWithValue("@Phone", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@Phone", partner.Phone);

                        if (string.IsNullOrEmpty(partner.Email))
                            cmd.Parameters.AddWithValue("@Email", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@Email", partner.Email);

                        if (partner.Rating.HasValue)
                            cmd.Parameters.AddWithValue("@Rating", partner.Rating.Value);
                        else
                            cmd.Parameters.AddWithValue("@Rating", DBNull.Value);

                        if (string.IsNullOrEmpty(partner.PartnerType))
                            cmd.Parameters.AddWithValue("@PartnerType", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@PartnerType", partner.PartnerType);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения: {ex.Message}");
                return false;
            }
        }

        // ==================== ПРОДУКТЫ ====================

        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Product ORDER BY Name";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product();
                            product.ID = reader.GetInt32(0);
                            product.TypeID = reader.GetInt32(1);
                            product.Article = reader.GetString(2);
                            product.Name = reader.GetString(3);
                            product.MinPrice = reader.GetDecimal(4);

                            if (reader.IsDBNull(5))
                                product.ProductionHours = null;
                            else
                                product.ProductionHours = reader.GetInt32(5);

                            if (reader.IsDBNull(6))
                                product.CostPrice = null;
                            else
                                product.CostPrice = reader.GetDecimal(6);

                            if (reader.IsDBNull(7))
                                product.ProductType = null;
                            else
                                product.ProductType = reader.GetString(7);

                            if (reader.IsDBNull(8))
                                product.Material = null;
                            else
                                product.Material = reader.GetInt32(8);

                            products.Add(product);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка получения продуктов: {ex.Message}");
            }
            return products;
        }

        // ==================== МАТЕРИАЛЫ ====================

        public List<Material> GetAllMaterials()
        {
            List<Material> materials = new List<Material>();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Material ORDER BY Name";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Material material = new Material();
                            material.ID = reader.GetInt32(0);
                            material.Name = reader.GetString(1);

                            if (reader.IsDBNull(2))
                                material.SupplierID = null;
                            else
                                material.SupplierID = reader.GetInt32(2);

                            if (reader.IsDBNull(3))
                                material.Unit = null;
                            else
                                material.Unit = reader.GetString(3);

                            if (reader.IsDBNull(4))
                                material.Cost = null;
                            else
                                material.Cost = reader.GetDecimal(4);

                            materials.Add(material);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка получения материалов: {ex.Message}");
            }
            return materials;
        }

        public List<MaterialStock> GetMaterialStocks()
        {
            List<MaterialStock> stocks = new List<MaterialStock>();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM MaterialStock";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MaterialStock stock = new MaterialStock();
                            stock.MaterialID = reader.GetInt32(0);

                            if (reader.IsDBNull(1))
                                stock.Quantity = null;
                            else
                                stock.Quantity = reader.GetDecimal(1);

                            if (reader.IsDBNull(2))
                                stock.MinQuantity = null;
                            else
                                stock.MinQuantity = reader.GetDecimal(2);

                            stocks.Add(stock);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка получения остатков: {ex.Message}");
            }
            return stocks;
        }

        // ==================== ПРОИЗВОДСТВО ====================

        public List<Production> GetAllProductions()
        {
            List<Production> productions = new List<Production>();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Production ORDER BY StartDate DESC";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Production prod = new Production();
                            prod.ID = reader.GetInt32(0);
                            prod.OrderItemID = reader.GetInt32(1);
                            prod.ProductID = reader.GetInt32(2);

                            if (reader.IsDBNull(3))
                                prod.StartDate = null;
                            else
                                prod.StartDate = reader.GetDateTime(3);

                            if (reader.IsDBNull(4))
                                prod.EndDate = null;
                            else
                                prod.EndDate = reader.GetDateTime(4);

                            if (reader.IsDBNull(5))
                                prod.Status = null;
                            else
                                prod.Status = reader.GetString(5);

                            productions.Add(prod);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка получения производств: {ex.Message}");
            }
            return productions;
        }

        // ==================== СОТРУДНИКИ ====================

        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees = new List<Employee>();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Employee ORDER BY FullName";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Employee employee = new Employee();
                            employee.ID = reader.GetInt32(0);
                            employee.FullName = reader.GetString(1);

                            if (reader.IsDBNull(2))
                                employee.Position = null;
                            else
                                employee.Position = reader.GetString(2);

                            employees.Add(employee);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка получения сотрудников: {ex.Message}");
            }
            return employees;
        }

        // ==================== ИСТОРИЯ ПРОДАЖ ====================

        public List<SalesHistory> GetPartnerSalesHistory(int partnerId)
        {
            List<SalesHistory> history = new List<SalesHistory>();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM SalesHistory WHERE PartnerID = @partnerId ORDER BY SaleDate DESC";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@partnerId", partnerId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                SalesHistory sale = new SalesHistory();
                                sale.ID = reader.GetInt32(0);
                                sale.PartnerID = reader.GetInt32(1);
                                sale.ProductID = reader.GetInt32(2);
                                sale.Quantity = reader.GetInt32(3);

                                if (reader.IsDBNull(4))
                                    sale.SaleDate = null;
                                else
                                    sale.SaleDate = reader.GetDateTime(4);

                                if (reader.IsDBNull(5))
                                    sale.TotalAmount = null;
                                else
                                    sale.TotalAmount = reader.GetDecimal(5);

                                history.Add(sale);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка получения истории: {ex.Message}");
            }
            return history;
        }

        public decimal GetPartnerTotalSales(int partnerId)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT ISNULL(SUM(TotalAmount), 0) FROM SalesHistory WHERE PartnerID = @partnerId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@partnerId", partnerId);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value && result != null)
                            return Convert.ToDecimal(result);
                        return 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка получения суммы: {ex.Message}");
                return 0;
            }
        }

        // ==================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ====================

        public string GetPartnerTypeName(int typeId, string partnerType)
        {
            if (!string.IsNullOrEmpty(partnerType))
                return partnerType.Trim();
            if (typeId == 1)
                return "ЗАО";
            if (typeId == 2)
                return "ООО";
            return "ИП";
        }

        public string GetRatingDisplay(decimal? rating)
        {
            if (!rating.HasValue)
                return "Нет оценки";
            return rating.Value.ToString("F2");
        }

        public int GetPartnerDiscount(decimal? rating)
        {
            if (!rating.HasValue)
                return 0;
            if (rating.Value >= 10)
                return 10;
            if (rating.Value >= 8)
                return 7;
            if (rating.Value >= 5)
                return 5;
            return 0;
        }

        public string GetProductName(int productId)
        {
            var products = GetAllProducts();
            var product = products.Find(p => p.ID == productId);
            if (product != null)
                return product.Name;
            return "Неизвестный продукт";
        }

        public string GetMaterialName(int materialId)
        {
            var materials = GetAllMaterials();
            var material = materials.Find(m => m.ID == materialId);
            if (material != null)
                return material.Name;
            return "Неизвестный материал";
        }
    }
}