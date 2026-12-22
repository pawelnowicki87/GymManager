(function () {
    const locale = document.currentScript?.getAttribute("data-locale");
    if (!locale) {
        throw new Error("Missing locale for contact validation.");
    }

    $.when(
        $.getJSON("/lib/cldr-core/supplemental/likelySubtags.json"),
        $.getJSON("/lib/cldr-core/supplemental/numberingSystems.json"),
        $.getJSON("/lib/cldr-core/supplemental/plurals.json"),
        $.getJSON("/lib/cldr-core/supplemental/ordinals.json"),
        $.getJSON("/lib/cldr-core/supplemental/currencyData.json"),
        $.getJSON("/lib/cldr-core/supplemental/timeData.json"),
        $.getJSON("/lib/cldr-core/supplemental/weekData.json"),
        $.getJSON(`/lib/cldr-dates-modern/main/${locale}/ca-gregorian.json`),
        $.getJSON(`/lib/cldr-dates-modern/main/${locale}/timeZoneNames.json`),
        $.getJSON(`/lib/cldr-numbers-modern/main/${locale}/numbers.json`),
        $.getJSON(`/lib/cldr-numbers-modern/main/${locale}/currencies.json`)
    ).then(function (...results) {
        Globalize.load(results.map(result => result[0]));
        Globalize.locale(locale);
        $(document).trigger("globalizeHasBeenLoadedEvent");
    });
})();
