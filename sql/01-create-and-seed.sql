use promotionsdb;
go

if object_id('dbo.tblpromotionproducts', 'u') is not null drop table dbo.tblpromotionproducts;
if object_id('dbo.tblpromotions', 'u') is not null drop table dbo.tblpromotions;
if object_id('dbo.tblproducts', 'u') is not null drop table dbo.tblproducts;
if object_id('dbo.tblcategories', 'u') is not null drop table dbo.tblcategories;
if object_id('dbo.tblusers', 'u') is not null drop table dbo.tblusers;
if object_id('dbo.tblroles', 'u') is not null drop table dbo.tblroles;
go

create table dbo.tblroles
(
    roleid int identity(1, 1) not null,
    name   nvarchar(50)       not null,
    constraint pk_tblroles primary key (roleid),
    constraint uq_tblroles_name unique (name)
);

create table dbo.tblusers
(
    userid       int identity(1, 1) not null,
    login        nvarchar(50)       not null,
    passwordhash varbinary(64)      not null,
    passwordsalt uniqueidentifier   not null,
    firstname    nvarchar(50)       not null,
    lastname     nvarchar(50)       not null,
    email        nvarchar(100)      not null,
    roleid       int                not null,
    isactive     bit                not null constraint df_tblusers_isactive default (1),
    constraint pk_tblusers primary key (userid),
    constraint uq_tblusers_login unique (login),
    constraint fk_tblusers_tblroles foreign key (roleid) references dbo.tblroles (roleid)
);

create table dbo.tblcategories
(
    categoryid int identity(1, 1) not null,
    name       nvarchar(50)       not null,
    constraint pk_tblcategories primary key (categoryid),
    constraint uq_tblcategories_name unique (name)
);

create table dbo.tblproducts
(
    productid     int identity(1, 1) not null,
    categoryid    int                not null,
    name          nvarchar(100)      not null,
    purchaseprice decimal(10, 2)     not null,
    saleprice     decimal(10, 2)     not null,
    isblocked     bit                not null constraint df_tblproducts_isblocked default (0),
    constraint pk_tblproducts primary key (productid),
    constraint fk_tblproducts_tblcategories foreign key (categoryid) references dbo.tblcategories (categoryid),
    constraint ck_tblproducts_prices check (purchaseprice >= 0 and saleprice >= purchaseprice)
);

create table dbo.tblpromotions
(
    promotionid     int identity(1, 1) not null,
    name            nvarchar(100)      not null,
    description     nvarchar(500)      null,
    startdate       date               not null,
    enddate         date               not null,
    createdbyuserid int                not null,
    constraint pk_tblpromotions primary key (promotionid),
    constraint fk_tblpromotions_tblusers foreign key (createdbyuserid) references dbo.tblusers (userid),
    constraint ck_tblpromotions_dates check (enddate >= startdate)
);

create table dbo.tblpromotionproducts
(
    promotionid     int           not null,
    productid       int           not null,
    discountpercent decimal(5, 2) not null,
    constraint pk_tblpromotionproducts primary key (promotionid, productid),
    constraint fk_tblpromotionproducts_tblpromotions foreign key (promotionid)
        references dbo.tblpromotions (promotionid) on delete cascade,
    constraint fk_tblpromotionproducts_tblproducts foreign key (productid)
        references dbo.tblproducts (productid),
    constraint ck_tblpromotionproducts_discount check (discountpercent > 0 and discountpercent <= 90)
);
go

insert into dbo.tblroles (name) values
(N'гість'),
(N'адміністратор'),
(N'менеджер товарів'),
(N'приймальник товару'),
(N'покупець'),
(N'продавець товару'),
(N'менеджер доставки'),
(N'зареєстрований користувач'),
(N'усі зареєстровані користувачі'),
(N'менеджер роботи з постачальниками'),
(N'менеджер складу'),
(N'маркетолог'),
(N'менеджер акцій'),
(N'менеджер новин'),
(N'фінансовий менеджер'),
(N'менеджер аукціонів'),
(N'користувач аукціону'),
(N'оператор підтримки'),
(N'контент-редактор'),
(N'аудитор');
go

-- пароль усіх користувачів: pass1234 (pbkdf2, hmac-sha512, 210000 ітерацій, сіль guid)

insert into dbo.tblusers (login, passwordhash, passwordsalt, firstname, lastname, email, roleid, isactive) values
(N'admin', 0x4f184854b6ea3979dd81605b1b2ce8a6d980bdebc365df844a6dedbe33638674, '7fd465d7-931f-4c93-9f25-f2d09197ed55', N'олена', N'коваленко', N'admin@shop.example', 2, 1),
(N'promo', 0xe68594ce1c22935cd07d9dc6aa711038a0ae41fea2b9a96a6d17509f4fac98e4, '5ef6e007-88ef-433f-8080-96af453ed6d7', N'ірина', N'мельник', N'promo@shop.example', 13, 1),
(N'promo2', 0x0bc33b2ff68a1eeeac9ee390b40eef3cf3d05079a7d4ec8f5ed77d30d661a961, '9ba50363-c1b3-447a-a5f1-f9fffaa3e145', N'андрій', N'шевченко', N'promo2@shop.example', 13, 1),
(N'goods', 0x4dd785feb67ac53c23306c4ff59cf61de21cc69c6be885bd5da2406437b09303, '04f81834-752b-4a78-8add-bf00529de242', N'максим', N'бондаренко', N'goods@shop.example', 3, 1),
(N'receiver', 0xbfe2d2275dc403ef7afb566cc58272aadd923b68bcdf8840208fe609cb3f40ab, '6733b5ab-409f-43f7-a03c-4e46596ffec3', N'олег', N'ткаченко', N'receiver@shop.example', 4, 1),
(N'buyer1', 0x6588cf4c97251b54ca66756754d30b03e4b87eb0c363e525ac15083669a802eb, '8f0e1efe-c332-433f-b2d7-e9af2a0ad688', N'наталія', N'кравчук', N'buyer1@shop.example', 5, 1),
(N'buyer2', 0x582a3bdf8be2d9d5cb1e8df2a63c37467140e48623d57ed36fd9afb2550944ee, '7647cf9a-6acd-4f15-a4bb-0ce25f2c7862', N'віктор', N'олійник', N'buyer2@shop.example', 5, 1),
(N'seller', 0x4a43d46007c786b4f066a6f902c4fb119f5e16be94e9bc4702c3ef6feb6f4206, '1b38558e-ccee-4d0d-a6fc-280f50b00451', N'тетяна', N'лисенко', N'seller@shop.example', 6, 1),
(N'delivery', 0x8d0cf96ac95348871638d2794d647b9ee3324c5fdb2819909a51677ddc32b06b, 'dadf779a-2109-42ba-807f-ae45d701ca92', N'сергій', N'руденко', N'delivery@shop.example', 7, 1),
(N'reguser', 0xa03b83a1c194ae57fc52ebd3d3dfc06df8503f157410bc5213f889f7dd3afeaf, 'c67a46f6-511d-4020-b661-1082fd3fd4e8', N'марія', N'савчук', N'reguser@shop.example', 8, 1),
(N'allreg', 0x1ceecbac1ca61335ae899a014389e9f36294e9ffdd9fcaa49638dfa804fad7d2, '7be58d39-f32e-495b-9f3d-7bb9e63f3090', N'юрій', N'поліщук', N'allreg@shop.example', 9, 1),
(N'suppliers', 0x8073dcc240494aa552607a0c9647b2286c717f5ea94e6597f39077a662d9eb27, 'd2183df7-c4bd-432c-93fa-ac1064fcb003', N'дмитро', N'гончар', N'suppliers@shop.example', 10, 1),
(N'stock', 0xedc589e6778c2608d9308e59a2c88452e649985dca5988a54095f56487ad72e6, '62c004de-cf89-479d-965c-c5a930dbe74e', N'анна', N'мороз', N'stock@shop.example', 11, 1),
(N'marketer', 0x2aa0d6dde29a6af76dd38e15e912ee5041802e0ef2b1bf63dad84d429e3c7c84, '238d0331-2899-4ac4-9f91-953d582ddaf0', N'богдан', N'павленко', N'marketer@shop.example', 12, 1),
(N'news', 0x0a6fde5f6ae321deb23eca6facebd38194463b98600da8038f75914e01d8b7dc, '63d3b4e8-1401-45d0-b340-4bf8ce84dcd4', N'софія', N'яковенко', N'news@shop.example', 14, 1),
(N'finance', 0xf5554d9e3b704e1725ea6fc7b7f679dcf91763923ab5124ba722a4a70d17d337, '625911ff-8b77-493c-ace9-e522521f2c97', N'роман', N'клименко', N'finance@shop.example', 15, 1),
(N'auction', 0x2dc6140d7aed088d055ad6c7b5faaeaf3916e0142abef4bd06f1d8208bb77df0, '47bddddb-c9a0-4b80-bcfd-d0ff7f29d861', N'леся', N'демченко', N'auction@shop.example', 16, 1),
(N'auctionuser', 0x4cc2f1a284b29b16473e695f5b73a35bf0cd18ddcf9720ac37b0638ac7060373, '76630aa8-e6c8-44aa-a205-6cfe56129fc0', N'павло', N'козак', N'auctionuser@shop.example', 17, 1),
(N'support', 0xb58ab8c80c4ae78372b1de2857e276a8faef8c0949895227e3df3464f11725be, '1a23f5d5-73be-4f35-852b-d1f8912789de', N'оксана', N'бойко', N'support@shop.example', 18, 1),
(N'editor', 0xf094b202b0c12ec5fec79442ba3968eea06ab09271f59137836104896cda997e, '26fc1839-7339-440d-9ad4-1bef97abc2cb', N'іван', N'кучер', N'editor@shop.example', 19, 1),
(N'auditor', 0x1ddf232bae264044913b2b8bec967a3f232d4f4fb7115a04d62af67acac5b415, 'c11b2997-64cb-4283-b01d-13ecdf0b3ee3', N'галина', N'романюк', N'auditor@shop.example', 20, 1),
(N'buyer3', 0x543861b2b5fc0c5cf09b9a6435d636f77fc5eee7206d5013a4ffa3bc7c991015, '8123eaee-e444-4305-ab4b-e8f5a28321cf', N'степан', N'приходько', N'buyer3@shop.example', 5, 1),
(N'buyer4', 0x1682dcf4faab0833abfceb0169cbaa0d06ab38076adc1cdd58df8d1819af0a15, '2e56c8ba-c0a7-48a5-acf4-e47634b4ad23', N'валерія', N'остапенко', N'buyer4@shop.example', 5, 1),
(N'guest1', 0x016377533da2a3bea8fdb6eef78597d1989060b3f1cc3018930b91c60a9ca299, '25f02b59-213f-4ec4-9ae7-02b158d08d06', N'тарас', N'гнатюк', N'guest1@shop.example', 1, 1);
go

insert into dbo.tblcategories (name) values
(N'смартфони'),
(N'ноутбуки'),
(N'планшети'),
(N'телевізори'),
(N'навушники'),
(N'побутова техніка'),
(N'меблі'),
(N'одяг'),
(N'взуття'),
(N'спорт'),
(N'іграшки'),
(N'книги'),
(N'канцелярія'),
(N'косметика'),
(N'продукти'),
(N'напої'),
(N'зоотовари'),
(N'садові товари'),
(N'автотовари'),
(N'інструменти');
go

insert into dbo.tblproducts (categoryid, name, purchaseprice, saleprice, isblocked) values
(1, N'смартфон nova x', 7853.66, 10932.35, 0),
(1, N'смартфон pixel lite', 14409.4, 17822.81, 0),
(2, N'ноутбук aero 14', 11503.31, 15659.06, 0),
(2, N'ноутбук pro 16', 9937.68, 11756.76, 0),
(3, N'планшет tab s', 452.7, 572.78, 0),
(3, N'планшет kids', 11208.61, 13738.56, 0),
(4, N'телевізор 43" led', 7548.96, 9400.2, 0),
(4, N'телевізор 55" oled', 12702.6, 18209.92, 0),
(5, N'навушники air', 6053.78, 8775.16, 0),
(5, N'навушники studio', 979.78, 1365.6, 0),
(6, N'пральна машина w7', 13135.98, 15701.1, 0),
(6, N'холодильник frost', 10598.25, 13964.97, 0),
(7, N'диван комфорт', 14330.06, 17382.41, 0),
(7, N'стіл офісний', 8122.45, 11491.13, 1),
(8, N'куртка зимова', 9599.66, 11930.07, 0),
(8, N'футболка базова', 1273.86, 1824.08, 0),
(9, N'кросівки run', 7137.77, 10341.9, 0),
(9, N'черевики шкіряні', 2167.03, 3020.11, 0),
(10, N'м''яч футбольний', 12210.0, 17411.37, 0),
(10, N'гантелі 10 кг', 316.62, 399.47, 0),
(11, N'конструктор city', 822.45, 1131.37, 0),
(11, N'лялька мрія', 5351.89, 7695.22, 0),
(12, N'роман лісова пісня', 5653.69, 7815.17, 0),
(12, N'довідник c#', 13023.44, 15910.53, 0),
(13, N'зошит 96 арк.', 8374.41, 12035.85, 0),
(13, N'ручка гелева', 7927.42, 9972.0, 0),
(14, N'крем для обличчя', 4044.65, 5605.65, 0),
(14, N'шампунь active', 2931.58, 3902.43, 0),
(15, N'кава зернова 1 кг', 8355.42, 10996.1, 0),
(15, N'чай чорний 100 г', 1985.81, 2676.02, 1),
(16, N'мінеральна вода 6 шт.', 13752.11, 17130.5, 0),
(16, N'сік яблучний 1 л', 5014.49, 7134.18, 0),
(17, N'корм для собак 10 кг', 8696.26, 10711.82, 0),
(17, N'наповнювач для котів', 195.96, 269.64, 0),
(18, N'лопата штикова', 5252.66, 6776.71, 0),
(18, N'насіння томатів', 4123.92, 5525.77, 0),
(19, N'автомобільний компресор', 10948.32, 13608.07, 0),
(19, N'килимки в салон', 1171.7, 1694.32, 0),
(20, N'дриль акумуляторний', 13655.11, 15788.02, 0),
(20, N'набір викруток', 8484.56, 11503.36, 0);
go

-- дати відносні до сьогодні: серед акцій є минулі, активні й майбутні

insert into dbo.tblpromotions (name, description, startdate, enddate, createdbyuserid) values
(N'чорна пʼятниця', N'акція: чорна пʼятниця', dateadd(day, -400, cast(getdate() as date)), dateadd(day, -394, cast(getdate() as date)), 2),
(N'новий рік', N'акція: новий рік', dateadd(day, -330, cast(getdate() as date)), dateadd(day, -320, cast(getdate() as date)), 3),
(N'весняний розпродаж', N'акція: весняний розпродаж', dateadd(day, -250, cast(getdate() as date)), dateadd(day, -240, cast(getdate() as date)), 2),
(N'день матері', N'акція: день матері', dateadd(day, -200, cast(getdate() as date)), dateadd(day, -195, cast(getdate() as date)), 3),
(N'літні знижки', N'акція: літні знижки', dateadd(day, -150, cast(getdate() as date)), dateadd(day, -140, cast(getdate() as date)), 2),
(N'повернення до школи', N'акція: повернення до школи', dateadd(day, -100, cast(getdate() as date)), dateadd(day, -90, cast(getdate() as date)), 3),
(N'золота осінь', N'акція: золота осінь', dateadd(day, -60, cast(getdate() as date)), dateadd(day, -50, cast(getdate() as date)), 2),
(N'тиждень техніки', N'акція: тиждень техніки', dateadd(day, -45, cast(getdate() as date)), dateadd(day, -38, cast(getdate() as date)), 3),
(N'тиждень краси', N'акція: тиждень краси', dateadd(day, -30, cast(getdate() as date)), dateadd(day, -24, cast(getdate() as date)), 2),
(N'спортивний марафон', N'акція: спортивний марафон', dateadd(day, -20, cast(getdate() as date)), dateadd(day, -14, cast(getdate() as date)), 3),
(N'книжковий фестиваль', N'акція: книжковий фестиваль', dateadd(day, -10, cast(getdate() as date)), dateadd(day, -4, cast(getdate() as date)), 2),
(N'хіт тижня', N'акція: хіт тижня', dateadd(day, -2, cast(getdate() as date)), dateadd(day, 6, cast(getdate() as date)), 3),
(N'осінній розпродаж', N'акція: осінній розпродаж', dateadd(day, -5, cast(getdate() as date)), dateadd(day, 10, cast(getdate() as date)), 2),
(N'смачна пʼятниця', N'акція: смачна пʼятниця', dateadd(day, -1, cast(getdate() as date)), dateadd(day, 3, cast(getdate() as date)), 3),
(N'подарунки до свят', N'акція: подарунки до свят', dateadd(day, 0, cast(getdate() as date)), dateadd(day, 14, cast(getdate() as date)), 2),
(N'чорна пʼятниця 2026', N'акція: чорна пʼятниця 2026', dateadd(day, 20, cast(getdate() as date)), dateadd(day, 24, cast(getdate() as date)), 3),
(N'різдвяні знижки', N'акція: різдвяні знижки', dateadd(day, 40, cast(getdate() as date)), dateadd(day, 55, cast(getdate() as date)), 2),
(N'новорічний розпродаж', N'акція: новорічний розпродаж', dateadd(day, 45, cast(getdate() as date)), dateadd(day, 60, cast(getdate() as date)), 3),
(N'зимовий спорт', N'акція: зимовий спорт', dateadd(day, 60, cast(getdate() as date)), dateadd(day, 75, cast(getdate() as date)), 2),
(N'зустріч весни', N'акція: зустріч весни', dateadd(day, 120, cast(getdate() as date)), dateadd(day, 130, cast(getdate() as date)), 3),
(N'день закоханих', N'акція: день закоханих', dateadd(day, 100, cast(getdate() as date)), dateadd(day, 104, cast(getdate() as date)), 2),
(N'великодній кошик', N'акція: великодній кошик', dateadd(day, 150, cast(getdate() as date)), dateadd(day, 160, cast(getdate() as date)), 3);
go

insert into dbo.tblpromotionproducts (promotionid, productid, discountpercent) values
(1, 1, 40),
(1, 18, 50),
(2, 2, 40),
(2, 19, 15),
(3, 3, 20),
(3, 20, 25),
(4, 4, 15),
(4, 21, 10),
(5, 5, 20),
(5, 22, 5),
(6, 6, 25),
(6, 23, 30),
(7, 7, 30),
(7, 24, 5),
(8, 8, 15),
(8, 25, 40),
(9, 9, 10),
(9, 26, 25),
(10, 10, 25),
(10, 27, 40),
(11, 11, 50),
(11, 28, 10),
(12, 12, 10),
(12, 29, 20),
(13, 13, 20),
(13, 30, 25),
(14, 14, 15),
(14, 31, 25),
(15, 15, 5),
(15, 32, 50),
(16, 16, 40),
(16, 33, 50),
(17, 17, 20),
(17, 34, 40),
(18, 18, 50),
(18, 35, 10),
(19, 19, 50),
(19, 36, 20),
(20, 20, 20),
(20, 37, 50),
(21, 21, 30),
(21, 38, 20),
(22, 22, 30),
(22, 39, 5);
go

select 'tblroles' as tablename, count(*) as rows from dbo.tblroles union all
select 'tblusers', count(*) from dbo.tblusers union all
select 'tblcategories', count(*) from dbo.tblcategories union all
select 'tblproducts', count(*) from dbo.tblproducts union all
select 'tblpromotions', count(*) from dbo.tblpromotions union all
select 'tblpromotionproducts', count(*) from dbo.tblpromotionproducts;
