window.leagueSession = {
    get: () => sessionStorage.getItem("tpc-access") === "granted",
    set: () => sessionStorage.setItem("tpc-access", "granted"),
    clear: () => sessionStorage.removeItem("tpc-access")
};
