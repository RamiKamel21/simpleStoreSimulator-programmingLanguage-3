# FuncStore — Simple Store Simulator

A desktop shopping simulator written in **F#** using **Windows Forms** on **.NET 8** (`net8.0-windows`), built to demonstrate functional programming principles with a clean separation between pure domain logic and GUI components.

## Features

- **Product Catalog**: Browse 5 predefined electronics products with a live price and description preview when an item is selected.
- **Shopping Cart Management**:
  - Add selected catalog products to your cart (`Add Selected >>`).
  - Remove individual selected items from your cart (`Remove Selected`).
  - View added items in insertion order alongside a live running total in EGP.
  - Validation prompts notify the user if **Add Selected >>** or **Remove Selected** is clicked without a selection.
- **Checkout & Receipt Generation**:
  - Computes the order total and displays a formatted receipt (`=== FuncStore Receipt ===`) in a **Checkout Summary** dialog.
  - Displays `"Your cart is empty!"` when checking out with an empty cart.
  - Automatically clears the cart after a non-empty checkout.

## Available Products

| Product | Price (EGP) | Description |
| --- | ---: | --- |
| Laptop | 15,000.00 | 15-inch laptop, 16GB RAM, 512GB SSD |
| Mouse | 350.00 | Wireless ergonomic optical mouse |
| Keyboard | 800.00 | Mechanical RGB backlit keyboard |
| Headphones | 1,200.00 | Noise-cancelling over-ear headphones |
| Monitor | 4,500.00 | 24-inch Full HD IPS monitor |

## Project Structure & Architecture

Files are listed below in the exact F# compilation order configured in `simpleStoreSimulator.fsproj`:

### Domain Logic
- **`Catalog.fs`** — Defines the immutable `Product` record (`Name`, `Price`, `Description`), the `products` list, and case-insensitive `findProductByName`.
- **`CartOperations.fs`** — Defines `ShoppingCart` (`string list`), `addToCart` (prepends valid product names), and `removeFromCart` (removes the first case-insensitive matching occurrence using an accumulator-based recursive helper).
- **`Checkout.fs`** — Implements `calculateTotal` and `buildReceipt` using `List.choose`, `List.sumBy`, `List.rev`, and `List.mapi`.

### GUI
- **`CatalogPanel.fs`** — Constructs the left-hand **Product Catalog** `GroupBox` (`CatalogUI`) with a product `ListBox`, details `Label`, and `GetSelectedProductName`.
- **`CartPanel.fs`** — Constructs the right-hand **Your Shopping Cart** `GroupBox` (`CartUI`) with a cart `ListBox`, live total `Label`, action buttons (`Add Selected >>`, `Remove Selected`, `Checkout`), `GetSelectedCartIndex`, and `Refresh`.
- **`StoreGUI.fs`** — Assembles the fixed-size (`725×450`) main `Form` (`FuncStore - Simple Store Simulator`), tracks `currentCart`, and wires button click events to the domain functions.

### Entry Point & Project File
- **`Program.fs`** — `[<STAThread>]` `[<EntryPoint>]` launching `StoreGUI.run ()`.
- **`simpleStoreSimulator.fsproj`** — .NET 8 Windows Forms F# project configuration (`WinExe`, `net8.0-windows`, `UseWindowsForms`).

## Functional Programming Highlights

- **Immutable Data Structures**: Uses immutable `Product` records and an immutable `string list` (`ShoppingCart`) for cart state transformations.
- **Option Types Over Nulls**: Product lookups (`findProductByName`) and UI selection getters (`GetSelectedProductName`, `GetSelectedCartIndex`) return `'a option` (`Some` / `None`).
- **Collection Pipelines**: Uses `List.tryFind`, `List.choose`, `List.sumBy`, `List.mapi`, and `List.rev` for declarative data processing.
- **Recursive List Processing**: Implements `removeFirst` in `CartOperations.fs` as an accumulator-based recursive function to remove only the first matching item.
- **Separation of Concerns**: Pure business logic (`Catalog`, `CartOperations`, `Checkout`) is decoupled from WinForms UI layout and event wiring (`CatalogPanel`, `CartPanel`, `StoreGUI`).

## Prerequisites

- **Windows** (required for `net8.0-windows` and Windows Forms)
- **[.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)** (or later)

## Getting Started

```bash
git clone https://github.com/RamiKamel21/simpleStoreSimulator-programmingLanguage-3.git
cd simpleStoreSimulator-programmingLanguage-3
dotnet build
dotnet run
```

## Usage & Sample Receipt

1. Select a product in the **Product Catalog** panel to inspect its name, price, and description.
2. Click **Add Selected >>** to add the product to **Your Shopping Cart** and update the running total.
3. *(Optional)* Select an item in **Your Shopping Cart** and click **Remove Selected** to remove one occurrence of it.
4. Click **Checkout** to display the **Checkout Summary** receipt dialog and reset the cart.

### Sample Receipt

```text
=== FuncStore Receipt ===

1. Mouse - 350.00 EGP
2. Keyboard - 800.00 EGP

-------------------------
TOTAL: 1150.00 EGP

Thank you for shopping!
```
