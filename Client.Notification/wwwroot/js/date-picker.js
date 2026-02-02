$(function () {
    $(document).on('focus', ".datepicker", function () {
        $(".datepicker").datepicker({
            beforeShow: function () {
                setTimeout(function () {
                    $('.ui-datepicker').css('z-index', 99999999999999); //bootstrap and jquery Ui datepicker issue
                }, 0);
            },
            dateFormat: 'dd/M/yy',
            changeMonth: true,
            changeYear: true,
            yearRange: "-200:-00"
        });
    });
    //$(".datetimers").datepicker({
    //    beforeShow: function () {
    //        setTimeout(function () {
    //            $('.ui-datepicker').css('z-index', 99999999999999); //bootstrap and jquery Ui datepicker issue
    //        }, 0);
    //    },
    //    dateFormat: 'dd/M/yy',
    //    changeMonth: true,
    //    changeYear: true,
    //    //yearRange: "1932:+nn"
    //    yearRange: "-200:-00"
    //    //minDate: '-100y',
    //    //maxDate: '-21y'

    //}).focus(function () {
    //    $(".ui-datepicker-next").hide();
    //    $(".ui-datepicker-prev").hide();
    //});

});


//another one start here

 $(function () {
                    //$(document).on('focus', ".datetimer", function () {
                    $(".datetimers").datepicker({
                        beforeShow: function () {
                            setTimeout(function () {
                                $('.ui-datepicker').css('z-index', 99999999999999); //bootstrap and jquery Ui datepicker issue
                            }, 0);
                        },
                        dateFormat: 'dd/M/yy',
                        changeMonth: true,
                        changeYear: true,
                        //yearRange: "1932:+nn"
                        yearRange: "-200:-00"
                        //minDate: '-100y',
                        //maxDate: '-21y'

                    }).focus(function () {
                        $(".ui-datepicker-next").hide();
                        $(".ui-datepicker-prev").hide();
                    });
                    //});
                    $.fn.modal.Constructor.prototype.enforceFocus = function () { };//bootstrap and jquery Ui datepicker issue
                });
  //last one start here
  $(function () {
      $(document).on('focus', ".datepicker", function () {
          $(".datepicker").datepicker({
              beforeShow: function () {
                  setTimeout(function () {
                      $('.ui-datepicker').css('z-index', 99999999999999); //bootstrap and jquery Ui datepicker issue
                  }, 0);
              },
              dateFormat: 'dd/M/yy',
              changeMonth: true,
              changeYear: true
          });
      });
      $.fn.modal.Constructor.prototype.enforceFocus = function () { };//bootstrap and jquery Ui datepicker issue
});