(()=>{
const forms=['M10 26 25 4l-3 9-10 15M6 19l10 7','M6 6l10 3 10-3v12l-10 10L6 18Z','M7 6h17v21H7ZM11 6v21m4-15h6m-6 5h6','M5 15 16 4l11 11-11 13ZM5 15h22M16 4l-4 11 4 13 4-13Z'];
const pictures=forms.map(d=>'data:image/svg+xml;charset=utf-8,'+encodeURIComponent('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32"><rect width="32" height="32" rx="6" fill="#183756"/><path d="'+d+'" fill="none" stroke="#f5d799" stroke-width="2" stroke-linejoin="round"/></svg>'));
window.itemIcon=id=>pictures[(id>=16384&&id<24576)?0:(id>=10240&&id<16384||id>=24576)?1:(id>=4608&&id<6200)?2:3];
})();
