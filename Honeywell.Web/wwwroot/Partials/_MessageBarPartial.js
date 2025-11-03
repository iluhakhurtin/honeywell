function _MessageBarPartial(elem) {
    //call base constructor
    _BasePartial.apply(this, arguments);

    // + Methods

    this.init = function () {
        this.isError = ko.observable(false);
        this.message = ko.observable("");
        ko.applyBindings(this, this.elem[0]);
    };

    this.showInfo = function (message) {
        this.isError(false);
        this.message(message);
    };

    this.showError = function (message) {
        this.isError(true);
        this.message(message);
    }

    this.clear = function () {
        this.message("");
    };

    // - Methods


    // + Methods calls

    this.init();

    // - Methods calls
}

_MessageBarPartial.prototype = new _BasePartial();