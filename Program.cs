using System.Net;
using System.Net.Http.Headers;

namespace ConsoleAppFinancialSystem;

class Program
{
    static HttpClient client = new HttpClient();

    static void ShowCustomer(Customer customer)
    {
        Console.WriteLine($"Name: {customer.FirstName} {customer.LastName}\tPhone: " +
        $"{customer.Phone}\tEmail: {customer.Email}");
    }

    static async Task<Uri> CreateCustomerAsync(Customer customer)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync(
            "api/Customers", customer);
        response.EnsureSuccessStatusCode();

        return response.Headers.Location!;
    }
    
    static async Task<Customer> GetCustomerAsync(string path)
    {
        Customer customer = null!;
        HttpResponseMessage response = await client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            customer = await response.Content.ReadAsAsync<Customer>();
        }
        return customer!;
    }

    static async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
        HttpResponseMessage response = await client.PutAsJsonAsync(
            $"api/Customers/{customer.Id}", customer);
        response.EnsureSuccessStatusCode();

        customer = await response.Content.ReadAsAsync<Customer>();
        return customer;
    }

    static async Task<HttpStatusCode> DeleteCustomerAsync(string id)
    {
        HttpResponseMessage response = await client.DeleteAsync(
            $"api/Customers/{id}");
        return response.StatusCode;
    }

    static void Main(string[] args)
    {
        RunAsync().GetAwaiter().GetResult();
    }

    static async Task RunAsync()
    {
        client.BaseAddress = new Uri("http://localhost:5230/");
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        try
        {
            Customer customer = new Customer
            {
                FirstName = "Justin",
                LastName = "Bieber",
                Phone = "123-456-7969",
                Email = "jb@gmail.com"
                // Address = "123 Main Street, Anytown, CA 12345",
                // DateOfBirth = new DateTime(2002, 08, 05)
            };

            var url = await CreateCustomerAsync(customer);
            Console.WriteLine($"Created at {url}");

            customer = await GetCustomerAsync(url.PathAndQuery);
            ShowCustomer(customer);

            Console.WriteLine("Updating FirstName Customer");
            customer.FirstName = "James";
            await UpdateCustomerAsync(customer);

            customer = await GetCustomerAsync(url.PathAndQuery);
            ShowCustomer(customer);

            var statusCode = await DeleteCustomerAsync(url.PathAndQuery);
            Console.WriteLine($"Deleted (HTTP Status = {(int)statusCode})");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        Console.ReadLine();
    }
}
