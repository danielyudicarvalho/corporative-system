$('.accordionfiltro').find(".collapse").collapse('hide');
$(".btn").tooltip();
CKEDITOR.config.readOnly = true;

if ($(".JustificativaTextArea").length > 0) {
    $('.JustificativaTextArea').ckeditor({
        removeButtons: 'Underline,JustifyCenter,Bold,Italic,Underline,Strike,Subscript,Superscript,RemoveFormat,Cut,Copy,Paste,PasteText,PasteFromWord,Undo,Redo,About,Link,Unlink,Anchor,Styles,Format,Font,FontSize,SpecialChar,TableTools,Tab,Table,Image,NumberedList,BulletedList,Outdent,Indent,Blockquote,CreateDiv,JustifyLeft,JustifyRight,JustifyBlock,BidiLtr,BidiRtl,InsertPre,a11yhelp,Scayt,wsc,HorizontalRule,spellchecker'
    });
}