function _VideoPlayerPartial(elem, videosUrl) {
    //call base constructor
    _BasePartial.apply(this, arguments);

    //urls
    this.videosUrl = videosUrl;

    // + Methods

    this.init = function () {
        this.video = this.elem.find('video')[0];
    };

    this.showVideo = function (fileName) {
        this.video.pause();
        this.video.src = this.videosUrl + fileName;
        this.video.load();
        this.video.play();
    };

    this.show = function (show) {
        if (show) {
            this.video.load();
            this.elem.show();
        } else {
            this.video.pause();
            this.elem.hide();
        }        
    };

    // - Methods


    // + Methods calls

    this.init();

    // - Methods calls
}

_VideoPlayerPartial.prototype = new _BasePartial();