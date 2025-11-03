function _NavigationPartial(elem) {
    //call base constructor
    _BasePartial.apply(this, arguments);

    
    // + Methods

    this.init = function () {
        ko.applyBindings(this, this.elem[0]);
    };

    this.onCatalogueClicked = function () {
        $(this).trigger("CatalogueSelected");
    };

    this.onUploadClicked = function () {
        $(this).trigger("UploadSelected");
    };

    // - Methods


    // + Methods calls

    this.init();

    // - Methods calls
}

_NavigationPartial.prototype = new _BasePartial();