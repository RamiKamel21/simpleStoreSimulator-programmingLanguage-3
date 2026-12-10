module CartPanel

open System.Drawing
open System.Windows.Forms
open Catalog
open CartOperations
open Checkout

type CartUI = {
    GroupBox: GroupBox
    BtnAdd: Button
    BtnRemove: Button
    BtnCheckout: Button
    GetSelectedCartIndex: unit -> int option
    Refresh: ShoppingCart -> unit
}

let create () : CartUI =
    let group = new GroupBox(Text = "Your Shopping Cart", Location = Point(365, 15), Size = Size(330, 380))

    let cartList = new ListBox(Location = Point(15, 25), Size = Size(300, 200), Font = new Font("Segoe UI", 10.0f))

    let totalLabel = new Label(
        Text = "Total: 0.00 EGP",
        Location = Point(15, 235),
        Size = Size(300, 30),
        Font = new Font("Segoe UI", 11.0f, FontStyle.Bold),
        ForeColor = Color.DarkGreen
    )

    let btnAdd = new Button(Text = "Add Selected >>", Location = Point(15, 275), Size = Size(145, 35))
    let btnRemove = new Button(Text = "Remove Selected", Location = Point(170, 275), Size = Size(145, 35))
    let btnCheckout = new Button(
        Text = "Checkout",
        Location = Point(15, 320),
        Size = Size(300, 40),
        BackColor = Color.SteelBlue,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 10.0f, FontStyle.Bold)
    )

    group.Controls.AddRange([| cartList; totalLabel; btnAdd; btnRemove; btnCheckout |])

    let refresh (cart: ShoppingCart) =
        cartList.Items.Clear()
        cart
        |> List.rev
        |> List.iter (fun name ->
            match findProductByName name with
            | Some p -> cartList.Items.Add(sprintf "%s - %.2f EGP" p.Name p.Price) |> ignore
            | None -> cartList.Items.Add(name) |> ignore
        )
        totalLabel.Text <- sprintf "Total: %.2f EGP" (calculateTotal cart)

    let getSelectedIndex () =
        if cartList.SelectedIndex >= 0 then Some cartList.SelectedIndex
        else None

    {
        GroupBox = group
        BtnAdd = btnAdd
        BtnRemove = btnRemove
        BtnCheckout = btnCheckout
        GetSelectedCartIndex = getSelectedIndex
        Refresh = refresh
    }