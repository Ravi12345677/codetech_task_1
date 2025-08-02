public class CartController : Controller
{
    private const string CartSessionKey = "Cart";

    public IActionResult Index()
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
        return View(cart);
    }

    public IActionResult AddToCart(int id)
    {
        var product = GetProductById(id); // Assume this method exists or use DB
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();

        var existing = cart.FirstOrDefault(c => c.Product.Id == id);
        if (existing != null)
            existing.Quantity++;
        else
            cart.Add(new CartItem { Product = product, Quantity = 1 });

        HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
        return RedirectToAction("Index", "Cart");
    }

    public IActionResult RemoveFromCart(int id)
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey);
        var item = cart.FirstOrDefault(c => c.Product.Id == id);
        if (item != null) cart.Remove(item);
        HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
        return RedirectToAction("Index");
    }

    private Product GetProductById(int id)
    {
        // For demo, return hardcoded data or pull from DB in real setup
        return new Product { Id = id, Name = "Sample", Price = 10 };
    }
}
