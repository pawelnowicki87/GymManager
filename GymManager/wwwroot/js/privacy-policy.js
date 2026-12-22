$(function () {
    const notice = $(".privacy-police-info");

    if ($.cookie("privacyPolicy") !== "1") {
        notice.show();
    }

    notice.find(".privacy-policy-btn").on("click", function () {
        notice.hide();
        $.cookie("privacyPolicy", "1", { path: "/", expires: 365 });
    });
});
