using System.Collections.Generic;

public static class LocalizedTexts
{
    public static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
    {
        { "menu_whisper_1", new[] { "You are not lost.", "Kaybolmadın." } },
        { "menu_whisper_2", new[] { "Stay near the fire.", "Ateşin yanında kal." } },
        { "menu_whisper_3", new[] { "Don't look back.", "Arkana bakma." } },
        { "menu_whisper_4", new[] { "Is anyone there?", "Kimse var mı?" } },
        { "menu_whisper_5", new[] { "The dark is listening.", "Karanlık dinliyor." } },
        { "menu_play", new[] { "Play", "Başla" } },
        { "menu_title", new[] { "Alex's sketchbook", "Alex'in eskiz defteri" } },
        { "menu_mouse", new[] { "Mouse", "Fare" } },
        { "menu_volume", new[] { "Volume", "Ses" } },
        { "menu_brightness", new[] { "Brightness", "Parlaklık" } },
        { "menu_camera", new[] { "Camera motion", "Kamera hareketi" } },
        { "menu_language", new[] { "Language: English", "Dil: Türkçe" } },
        { "menu_resume", new[] { "Close the book", "Defteri kapat" } },
        { "menu_main", new[] { "Main menu", "Ana menüye dön" } },
        { "menu_quit", new[] { "Quit", "Çık" } },
        { "prompt_read", new[] { "{0} - Read the note", "{0} - Notu oku" } },
        { "prompt_light", new[] { "{0} - Light the {1}", "{0} - {1} yak" } },
        { "prompt_cold", new[] { "The {0} is cold. Light it with a burning torch", "{0} soğuk. Yanan bir meşaleyle yak" } },
        { "prompt_turn", new[] { "{0} - Turn the stone", "{0} - Taşı çevir" } },
        { "prompt_place", new[] { "Hold {0} - Place {1}", "{0} basılı tut - {1} yerleştir" } },
        { "prompt_requires", new[] { "Requires {0}", "{0} gerekli" } },
        { "prompt_relight", new[] { "Hold {0} - Light torch", "{0} basılı tut - Meşaleyi yak" } },
        { "prompt_hide", new[] { "E / Q - Hide", "E / Q - Saklan" } },
        { "prompt_leave", new[] { "E / Q - Leave", "E / Q - Çık" } },
        { "win_line", new[] { "You came.", "Geldin." } },
        { "chalk_left", new[] {
            "WASD - walk.  Shift - run.  G - drop.\nQ - left hand.  E - right hand.\nHold the key to swap or place.",
            "WASD - yürü.  Shift - koş.  G - bırak.\nQ - sol el.  E - sağ el.\nDeğiştirmek ya da koymak için tuşu basılı tut." } },
        { "chalk_right", new[] {
            "Click uses what that hand holds.\nThe torch can burn what hunts you.\nStay in the light.",
            "Tık o elde ne varsa onu kullanır.\nMeşale seni avlayanı yakabilir.\nIşıkta kal." } },
        { "note_1", new[] {
            "You are not lost. You drew this place once, you just don't remember. Stay near the fire when the dark gets loud. Three things are missing. Bring them back to where they belong.",
            "Kaybolmadın. Burayı bir zamanlar sen çizdin, yalnızca hatırlamıyorsun. Karanlık gürültü yapınca ateşin yanında kal. Üç şey eksik. Onları ait oldukları yere geri götür." } },
        { "note_2", new[] {
            "\"Same order every night,\" she said. \"First the door, so nothing gets in. Then the stairs, so I can come to you. Then the window, so you see the sky. Your bed is last. By then you're not afraid.\"",
            "\"Her gece aynı sıra,\" dedi. \"Önce kapı, içeri bir şey girmesin. Sonra merdiven, sana gelebileyim. Sonra pencere, gökyüzünü gör. Yatağın en son. O zamana kadar korkun geçer.\"" } },
        { "note_3", new[] {
            "Eleven missed calls from Lily. I kept the phone face down on the table. After the match, I told myself. I'll call her back after the match.",
            "Lily'den on bir cevapsız arama. Telefonu masada ters çevirmiştim. Maçtan sonra, dedim kendime. Maçtan sonra onu geri ararım." } },
        { "note_4", new[] {
            "Sunday table. Mum sits by the window, where the sun gets her first. Dad across from her, heavy as an anchor. The little bird next to Dad, on the side with the candle, so he can cut her bread. And me, last, still drawing.",
            "Pazar sofrası. Annem pencerenin yanında, güneş önce ona vurur. Babam karşısında, çapa gibi ağır. Küçük kuş babamın yanında, mumun olduğu tarafta, ekmeğini kessin diye. Ben en sonda, hâlâ çiziyorum." } },
        { "note_5", new[] {
            "21:40. She goes on stage at 22:00. I said I'd be there. It's raining. I can make it if I don't slow down.",
            "21.40. Saat 22.00'de sahneye çıkacak. Orada olacağım dedim. Yağmur yağıyor. Yavaşlamazsam yetişirim." } },
        { "note_6", new[] {
            "Lily says my mazes are too easy. So I made this one with walls that move. She laughed for ten minutes. Then she asked me not to leave her alone in it.",
            "Lily labirentlerimin çok kolay olduğunu söylüyor. Ben de duvarları oynayan bunu yaptım. On dakika güldü. Sonra onu içinde yalnız bırakmamamı istedi." } },
        { "note_7", new[] {
            "Patient shows no response to voice. Family member visits daily. Brings drawings. Reads them aloud.",
            "Hasta sese yanıt vermiyor. Yakını her gün geliyor. Resim getiriyor. Yüksek sesle anlatıyor." } },
        { "note_8", new[] {
            "I remember. My name is Alex. I was late, and I am so sorry. It is quiet down there, and then it isn't. Someone is still waiting. Go.",
            "Hatırlıyorum. Adım Alex. Geç kaldım ve çok üzgünüm. Aşağısı sessiz, sonra değil. Biri hâlâ bekliyor. Git." } },
    };
}
