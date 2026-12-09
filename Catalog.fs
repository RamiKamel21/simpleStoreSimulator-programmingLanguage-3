module Catalog

open System

type Product = {
    Name: string
    Price: decimal
    Description: string
}

let products: Product list = [
    { Name = "Laptop"; Price = 15000.00m; Description = "15-inch laptop, 16GB RAM, 512GB SSD" }
    { Name = "Mouse"; Price = 350.00m; Description = "Wireless ergonomic optical mouse" }
    { Name = "Keyboard"; Price = 800.00m; Description = "Mechanical RGB backlit keyboard" }
    { Name = "Headphones"; Price = 1200.00m; Description = "Noise-cancelling over-ear headphones" }
    { Name = "Monitor"; Price = 4500.00m; Description = "24-inch Full HD IPS monitor" }
]

let findProductByName (name: string) : Product option =
    products
    |> List.tryFind (fun p -> p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))