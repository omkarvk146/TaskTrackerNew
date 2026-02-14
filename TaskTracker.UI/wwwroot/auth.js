window.authStorage = {
    setToken: function (token) {
        localStorage.setItem("auth_token", token);
    },
    getToken: function () {
        return localStorage.getItem("auth_token");
    },
    clearToken: function () {
        localStorage.removeItem("auth_token");
    }
};
