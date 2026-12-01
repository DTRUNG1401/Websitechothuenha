/* =====================================================================
   RentHouse – JavaScript trang quản trị
   Lỗi nhập liệu dùng class mặc định của jQuery Validation Unobtrusive
   (input-validation-error, field-validation-error) – kiểu nằm trong theme.css.
   ===================================================================== */
(function ($) {
    'use strict';

    // Form có data-confirm: hỏi lại trước khi gửi (xóa, hủy, đổi trạng thái...)
    $(document).on('submit', 'form[data-confirm]', function (e) {
        if (!window.confirm($(this).attr('data-confirm'))) {
            e.preventDefault();
        }
    });

    // Kiểm tra ảnh ngay ở trình duyệt: đúng định dạng, dưới 2MB, xem trước ảnh.
    // Ô chọn nhiều ảnh (multiple, data-max-count): kiểm tra từng file và số lượng, xem trước dạng ảnh nhỏ.
    $(document).on('change', 'input[type=file][data-max-size]', function () {
        var input = this;
        var maxSize = parseInt($(input).attr('data-max-size'), 10);
        var maxCount = parseInt($(input).attr('data-max-count'), 10);
        var $error = $('#' + input.id + '-client-error');
        var preview = $(input).attr('data-preview');
        var $previewList = $($(input).attr('data-preview-list') || []);
        $error.text('');
        $previewList.empty();

        if (!input.files || input.files.length === 0) {
            return;
        }

        if (!isNaN(maxCount) && input.files.length > maxCount) {
            $error.text('Chỉ chọn tối đa ' + maxCount + ' ảnh mỗi lần.');
            input.value = '';
            return;
        }

        for (var i = 0; i < input.files.length; i++) {
            var file = input.files[i];
            if (!/\.(jpe?g|png|webp)$/i.test(file.name)) {
                $error.text(file.name + ': chỉ nhận ảnh JPG, PNG hoặc WEBP.');
                input.value = '';
                return;
            }
            if (file.size > maxSize) {
                $error.text(file.name + ': ảnh phải nhỏ hơn 2MB (ảnh đã chọn: ' + (file.size / 1024 / 1024).toFixed(2) + 'MB).');
                input.value = '';
                return;
            }
        }

        if (!window.URL || !window.URL.createObjectURL) {
            return;
        }
        if (preview) {
            $(preview).attr('src', window.URL.createObjectURL(input.files[0]));
        }
        for (var j = 0; j < input.files.length && $previewList.length; j++) {
            $('<img>', { src: window.URL.createObjectURL(input.files[j]), alt: input.files[j].name }).appendTo($previewList);
        }
    });

    // Hiển thị giá đã định dạng dưới ô nhập: 6500000 => 6.500.000 đ/tháng
    var $price = $('#Price');
    var $pricePreview = $('#pricePreview');
    function updatePricePreview() {
        var value = parseInt($price.val(), 10);
        if (isNaN(value) || value <= 0) {
            $pricePreview.text('');
            return;
        }
        $pricePreview.text(value.toString().replace(/\B(?=(\d{3})+(?!\d))/g, '.') + ' đ/tháng');
    }
    if ($price.length && $pricePreview.length) {
        $price.on('input', updatePricePreview);
        updatePricePreview();
    }
})(jQuery);
