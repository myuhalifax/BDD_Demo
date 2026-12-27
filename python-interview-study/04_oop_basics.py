"""04 OOP basics. Run me."""


class ApiClient:
    base_url = "https://example.com"        # class variable: shared

    def __init__(self, token):
        self.token = token                  # instance variables
        self.calls = 0

    def get_user(self, user_id):
        self.calls += 1
        return {"id": user_id, "auth": self.token}

    def post_user(self, name):
        self.calls += 1
        return {"name": name, "auth": self.token}

    def __str__(self):
        return f"ApiClient({self.base_url}, calls={self.calls})"


class AdminClient(ApiClient):               # inheritance
    def delete_user(self, user_id):
        self.calls += 1
        return {"deleted": user_id}


client = ApiClient("secret-token")
assert client.get_user(1) == {"id": 1, "auth": "secret-token"}
assert client.post_user("Alex")["name"] == "Alex"
assert client.calls == 2

other = ApiClient("other-token")
assert other.calls == 0                     # instance state is separate
assert other.base_url == ApiClient.base_url  # class state is shared

admin = AdminClient("admin-token")
assert admin.get_user(2)["id"] == 2         # inherited method
assert admin.delete_user(2) == {"deleted": 2}
assert isinstance(admin, ApiClient)

print(client)
print("OK")
