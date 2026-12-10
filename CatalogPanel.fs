module CatalogPanel

open System.Drawing
open System.Windows.Forms
open Catalog

type CatalogUI = {
    GroupBox: GroupBox
    ProductList: ListBox
    GetSelectedProductName: unit -> string option
}

let create () : CatalogUI =
    let group = new GroupBox(Text = "Product Catalog", Location = Point(15, 15), Size = Size(330, 380))

    let listBox = new ListBox(Location = Point(15, 25), Size = Size(300, 230), Font = new Font("Segoe UI", 10.0f))
    products |> List.iter (fun p -> listBox.Items.Add(sprintf "%s - %.2f EGP" p.Name p.Price) |> ignore)

    let descLabel = new Label(
        Text = "Select a product to view details.",
        Location = Point(15, 265),
        Size = Size(300, 95),
        Font = new Font("Segoe UI", 9.5f),
        BorderStyle = BorderStyle.FixedSingle,
        Padding = Padding(5)
    )

    listBox.SelectedIndexChanged.Add(fun _ ->
        if listBox.SelectedIndex >= 0 then
            let p = products.[listBox.SelectedIndex]
            descLabel.Text <- sprintf "Name: %s\nPrice: %.2f EGP\nDescription: %s" p.Name p.Price p.Description
    )

    group.Controls.AddRange([| listBox; descLabel |])

    let getSelected () =
        if listBox.SelectedIndex >= 0 then Some products.[listBox.SelectedIndex].Name
        else None

    { GroupBox = group; ProductList = listBox; GetSelectedProductName = getSelected }