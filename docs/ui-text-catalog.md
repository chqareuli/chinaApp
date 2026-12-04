# Interface text review catalogue

Generated from frontend templates, component strings and backend messages. Dynamic/backend candidates may contain technical text. Edit the Correction column or the JSON correction field; IDs and source locations allow changes to be applied accurately. Dictionary article text and credentials are excluded.

| ID | Kind | Current text | Correction | Source |
|---|---|---|---|---|
| UI-0001 | backend-message | {request.FirstName.Trim()} {request.LastName!.Trim()} | | src/Chiniseapp.Api/Controllers/EditorsController.cs:162 |
| UI-0002 | backend-message | {request.FirstName.Trim()} {request.LastName.Trim()} | | src/Chiniseapp.Api/Controllers/EditorsController.cs:94 |
| UI-0003 | backend-message | A homograph's linked pronunciation is missing. Select another pronunciation or unlink the homograph before removing it. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:193 |
| UI-0004 | backend-message | An editor with this email already exists. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:156; src/Chiniseapp.Api/Controllers/EditorsController.cs:219 |
| UI-0005 | backend-message | An entry may contain at most 10,000 segments. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:32 |
| UI-0006 | backend-message | An inline annotation has an unsupported parent or text field. Reinsert the annotation in a definition or example. | | src/Chiniseapp.Infrastructure/Entries/EntryExportSerializer.cs:303 |
| UI-0007 | backend-message | At least one Pinyin pronunciation is required for publication. · 发布前须至少填写一项拼音。 | | src/Chiniseapp.Infrastructure/Entries/EntryPublicationValidator.cs:12 |
| UI-0008 | backend-message | At most {maximum} values are allowed. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:205 |
| UI-0009 | backend-message | Check the date range. | | src/Chiniseapp.Api/Controllers/EntryExportsController.cs:22 |
| UI-0010 | backend-message | Check the profile fields. · 请检查个人信息。 | | src/Chiniseapp.Api/Controllers/EditorsController.cs:88; src/Chiniseapp.Api/Controllers/EditorsController.cs:237 |
| UI-0011 | backend-message | Choose a language and enter 1–100,000 characters. | | src/Chiniseapp.Api/Controllers/SupportMaterialsController.cs:32 |
| UI-0012 | backend-message | Choose a PNG, JPEG or WebP image. | | src/Chiniseapp.Api/Controllers/MediaController.cs:69; src/Chiniseapp.Api/Controllers/MediaController.cs:190 |
| UI-0013 | backend-message | Choose an image up to 5 MB. · 请选择不超过5 MB的图片。 | | src/Chiniseapp.Api/Controllers/MediaController.cs:64 |
| UI-0014 | backend-message | Comment target must belong to this entry. | | src/Chiniseapp.Infrastructure/Comments/CommentService.cs:64 |
| UI-0015 | backend-message | Comment text is required. | | src/Chiniseapp.Infrastructure/Comments/CommentService.cs:40; src/Chiniseapp.Infrastructure/Comments/CommentService.cs:120 |
| UI-0016 | backend-message | Complete the grammatical groups and senses before publication. · 发布前请补全语法组与义项。 | | src/Chiniseapp.Infrastructure/Entries/EntryPublicationValidator.cs:46 |
| UI-0017 | backend-message | Configuration section '{JwtOptions.SectionName}' was not found. | | src/Chiniseapp.Infrastructure/Auth/JwtAuthenticationExtensions.cs:18 |
| UI-0018 | backend-message | Connection string 'DefaultConnection' was not found. | | src/Chiniseapp.Infrastructure/DependencyInjection.cs:32 |
| UI-0019 | backend-message | Current editor does not exist. | | src/Chiniseapp.Infrastructure/Comments/CommentService.cs:46 |
| UI-0020 | backend-message | Current editor not found. | | src/Chiniseapp.Infrastructure/Entries/EntryService.cs:209 |
| UI-0021 | backend-message | Current password is incorrect. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:111 |
| UI-0022 | backend-message | Each name or WeChat value must be at most 200 characters. · 每个字段最多200字。 | | src/Chiniseapp.Api/Controllers/EditorsController.cs:146 |
| UI-0023 | backend-message | Edit new_entry content | | src/Chiniseapp.Api/Controllers/EntriesController.cs:80 |
| UI-0024 | backend-message | Email already exists. · 邮箱已存在。 | | src/Chiniseapp.Api/Controllers/EditorsController.cs:93 |
| UI-0025 | backend-message | Enter a valid email. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:243 |
| UI-0026 | backend-message | Enter a valid email. · 请输入有效邮箱。 | | src/Chiniseapp.Api/Controllers/EditorsController.cs:91 |
| UI-0027 | backend-message | Enter an image name (1–200 characters). · 请输入图片名称。 | | src/Chiniseapp.Api/Controllers/MediaController.cs:43 |
| UI-0028 | backend-message | Enter at least one Chinese character or two letters. | | src/Chiniseapp.Api/Controllers/EntriesController.cs:22 |
| UI-0029 | backend-message | Enter the homograph label. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:194 |
| UI-0030 | backend-message | Entry {entryId} does not exist. | | src/Chiniseapp.Infrastructure/Comments/CommentService.cs:44; src/Chiniseapp.Infrastructure/ReferenceMaterials/ReferenceMaterialService.cs:20 |
| UI-0031 | backend-message | Entry {id} does not exist. | | src/Chiniseapp.Infrastructure/Entries/EntryService.cs:109; src/Chiniseapp.Infrastructure/Entries/EntryService.cs:206 |
| UI-0032 | backend-message | Entry is already in that status. | | src/Chiniseapp.Infrastructure/Entries/EntryService.cs:214 |
| UI-0033 | backend-message | Every grammatical group must have a selected part of speech (POS) before publication. · 发布前须为每个语法组选择词性（POS）。 | | src/Chiniseapp.Infrastructure/Entries/EntryPublicationValidator.cs:42 |
| UI-0034 | backend-message | Export profile 3 validation: {error.Message} | | src/Chiniseapp.Infrastructure/Entries/EntryExportSerializer.cs:156 |
| UI-0035 | backend-message | First and last names are required. · 请填写名和姓。 | | src/Chiniseapp.Api/Controllers/EditorsController.cs:144 |
| UI-0036 | backend-message | Full name must be at most 200 characters. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:241 |
| UI-0037 | backend-message | Full name must be at most 200 characters. · 姓名最多200字。 | | src/Chiniseapp.Api/Controllers/EditorsController.cs:95 |
| UI-0038 | backend-message | Homograph pronunciation links are missing or duplicated. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:179 |
| UI-0039 | backend-message | Image must be at most 5 MB. | | src/Chiniseapp.Api/Controllers/MediaController.cs:183 |
| UI-0040 | backend-message | Image name must be at most 200 characters. | | src/Chiniseapp.Api/Controllers/MediaController.cs:172 |
| UI-0041 | backend-message | Invalid pronunciation or traditional-form identity. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:214 |
| UI-0042 | backend-message | Invalid, duplicate, or foreign segment identity. Reload the entry and retry. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:23 |
| UI-0043 | backend-message | Lemma (headword) is required. | | src/Chiniseapp.Infrastructure/Entries/EntryService.cs:320 |
| UI-0044 | backend-message | Lemma must be 255 characters or fewer. | | src/Chiniseapp.Infrastructure/Entries/EntryService.cs:325 |
| UI-0045 | backend-message | Maximum 2 active Supervisors. · 最多2位启用的主管。 | | src/Chiniseapp.Api/Controllers/EditorsController.cs:152; src/Chiniseapp.Api/Controllers/EditorsController.cs:203; src/Chiniseapp.Api/Controllers/EditorsController.cs:307 |
| UI-0046 | backend-message | Media {m.Id} has an invalid inline position. | | src/Chiniseapp.Infrastructure/Entries/EntryExportSerializer.cs:124; src/Chiniseapp.Infrastructure/Entries/EntryExportSerializer.cs:142 |
| UI-0047 | backend-message | Merge duplicate POS groups before review · 送审前请合并重复的词性组 | | src/Chiniseapp.Infrastructure/Entries/EntryPublicationValidator.cs:40 |
| UI-0048 | backend-message | Message body is required. | | src/Chiniseapp.Infrastructure/Notifications/NotificationService.cs:103 |
| UI-0049 | backend-message | Name and an 8–1024 character password are required. · 请填写姓名和8–1024位密码。 | | src/Chiniseapp.Api/Controllers/EditorsController.cs:141 |
| UI-0050 | backend-message | Name and email are required. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:208 |
| UI-0051 | backend-message | Name must contain 1–200 characters. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:81 |
| UI-0052 | backend-message | No active recipients. | | src/Chiniseapp.Infrastructure/Notifications/NotificationService.cs:109 |
| UI-0053 | backend-message | No refresh token cookie present. | | src/Chiniseapp.Api/Controllers/AuthController.cs:40 |
| UI-0054 | backend-message | Password must contain 8–1024 characters. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:107 |
| UI-0055 | backend-message | Password must contain 8–1024 characters. · 密码须为8–1024位。 | | src/Chiniseapp.Api/Controllers/EditorsController.cs:320 |
| UI-0056 | backend-message | Pinyin values must be nonempty, distinct and limited to six. · 拼音须非空且唯一，最多六项。 | | src/Chiniseapp.Infrastructure/Entries/EntryPublicationValidator.cs:15 |
| UI-0057 | backend-message | Pronunciations and traditional forms must be nonempty, unique, and at most 255 characters. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:212 |
| UI-0058 | backend-message | Recipient editor does not exist. | | src/Chiniseapp.Infrastructure/Notifications/NotificationService.cs:122 |
| UI-0059 | backend-message | Reply must refer to a comment on this entry. | | src/Chiniseapp.Infrastructure/Comments/CommentService.cs:59 |
| UI-0060 | backend-message | Set it via 'dotnet user-secrets set ConnectionStrings:DefaultConnection \"...\"' in Chiniseapp.Api. | | src/Chiniseapp.Infrastructure/DependencyInjection.cs:33 |
| UI-0061 | backend-message | Set Jwt:SigningKey/Issuer/Audience via 'dotnet user-secrets' in Chiniseapp.Api. | | src/Chiniseapp.Infrastructure/Auth/JwtAuthenticationExtensions.cs:19 |
| UI-0062 | backend-message | The image link changed. Reload the entry. | | src/Chiniseapp.Api/Controllers/MediaController.cs:227 |
| UI-0063 | backend-message | The image link changed. Reload the entry. · 图片链接已更改，请重新加载词目。 | | src/Chiniseapp.Api/Controllers/MediaController.cs:258 |
| UI-0064 | backend-message | The last active supervisor cannot be deactivated. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:287 |
| UI-0065 | backend-message | The last active supervisor cannot be demoted or deactivated. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:228 |
| UI-0066 | backend-message | The new password must contain at least 8 characters. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:213 |
| UI-0067 | backend-message | This entry was modified by someone else since you loaded it. Reload and try again. | | src/Chiniseapp.Api/Controllers/EntriesController.cs:98 |
| UI-0068 | backend-message | This link has a target list. Reload the current editor before changing it. · 此链接包含目标列表，请重新加载编辑器后再修改。 | | src/Chiniseapp.Infrastructure/Entries/CrossReferenceRules.cs:33 |
| UI-0069 | backend-message | This stage is not eligible for export. | | src/Chiniseapp.Api/Controllers/EntryExportsController.cs:23 |
| UI-0070 | backend-message | Unknown cross-reference type or placement. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:104 |
| UI-0071 | backend-message | Unknown entry status. | | src/Chiniseapp.Domain/Rules/EntryStatusPriority.cs:21 |
| UI-0072 | backend-message | Unknown export format. | | src/Chiniseapp.Api/Controllers/EntryExportsController.cs:20 |
| UI-0073 | backend-message | Unknown homograph label mode. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:184 |
| UI-0074 | backend-message | Unknown marker category. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:95 |
| UI-0075 | backend-message | Unknown role '{request.Role}'. | | src/Chiniseapp.Api/Controllers/EditorsController.cs:137; src/Chiniseapp.Api/Controllers/EditorsController.cs:192 |
| UI-0076 | backend-message | Unknown status '{request.TargetStatus}'. | | src/Chiniseapp.Api/Controllers/EntriesController.cs:126 |
| UI-0077 | backend-message | Unlink the pronunciation before selecting independent label mode. | | src/Chiniseapp.Infrastructure/Entries/EntryTreeMapper.cs:190 |
| UI-0078 | backend-message | You can only archive your own comments. | | src/Chiniseapp.Api/Controllers/CommentsController.cs:68 |
| UI-0079 | backend-message | You can only edit your own comments. | | src/Chiniseapp.Api/Controllers/CommentsController.cs:49 |
| UI-0080 | backend-message | Your role cannot comment on this entry in its current status. | | src/Chiniseapp.Api/Controllers/CommentsController.cs:33 |
| UI-0081 | backend-message | Your role cannot create entries. | | src/Chiniseapp.Infrastructure/Entries/EntryService.cs:58 |
| UI-0082 | backend-message | Your role cannot edit this entry in its current status. | | src/Chiniseapp.Infrastructure/Entries/EntryService.cs:113 |
| UI-0083 | backend-message | სახელი უკვე გამოყენებულია. · 图片名称已被使用。 | | src/Chiniseapp.Api/Controllers/MediaController.cs:51 |
| UI-0084 | backend-message | სახელი უკვე გამოყენებულია. აირჩიეთ სხვა სახელი ან გამოიყენეთ არსებული სურათი. | | src/Chiniseapp.Api/Controllers/MediaController.cs:179 |
| UI-0085 | backend-message | შეიყვანეთ სურათის სახელი. | | src/Chiniseapp.Api/Controllers/MediaController.cs:171 |
| UI-0086 | controlled-vocabulary | არაბ. · არაბ. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0087 | controlled-vocabulary | ახ. წ. · ახ. წ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0088 | controlled-vocabulary | ბერძ. · ბერძ. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0089 | controlled-vocabulary | გადატ. · გადატ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0090 | controlled-vocabulary | გერმ. · გერმ. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0091 | controlled-vocabulary | და ა.შ. · და ა.შ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0092 | controlled-vocabulary | და მისთ. · და მისთ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0093 | controlled-vocabulary | ებრ. · ებრ. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0094 | controlled-vocabulary | ესპ. · ესპ. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0095 | controlled-vocabulary | იაპ. · იაპ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0096 | controlled-vocabulary | ითქმ. · ითქმ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0097 | controlled-vocabulary | ინგ. · ინგ. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0098 | controlled-vocabulary | იტალ. · იტალ. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0099 | controlled-vocabulary | იხ. ანტ. · იხ. ანტ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0100 | controlled-vocabulary | იხ. სურ. · იხ. სურ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0101 | controlled-vocabulary | კორ. · კორ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0102 | controlled-vocabulary | ლათ. · ლათ. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0103 | controlled-vocabulary | მაგ. · მაგ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0104 | controlled-vocabulary | მანჯურ. · მანჯურ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0105 | controlled-vocabulary | მონღ. · მონღ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0106 | controlled-vocabulary | რუს. · რუს. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0107 | controlled-vocabulary | სანსკრ. · სანსკრ. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0108 | controlled-vocabulary | ტიბეტ. · ტიბეტ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0109 | controlled-vocabulary | ფრან. · ფრან. | | frontend/editorial-panel/tools/real-vocabularies.json:1; frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0110 | controlled-vocabulary | ფრანგ. · ფრანგ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0111 | controlled-vocabulary | ჩვეულ. · ჩვეულ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0112 | controlled-vocabulary | ძვ. წ. · ძვ. წ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0113 | controlled-vocabulary | წ. · წ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0114 | controlled-vocabulary | წწ. · წწ. | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0115 | controlled-vocabulary | 中医 · 中医学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0116 | controlled-vocabulary | 中药 · 中药学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0117 | controlled-vocabulary | 乐 · 音乐 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0118 | controlled-vocabulary | 书 · 书面语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0119 | controlled-vocabulary | 书法 · 书法 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0120 | controlled-vocabulary | 交 · 交通 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0121 | controlled-vocabulary | 介 · 介词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0122 | controlled-vocabulary | 代 · 代词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0123 | controlled-vocabulary | 伊 · 伊斯兰教 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0124 | controlled-vocabulary | 会 · 会计 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0125 | controlled-vocabulary | 体 · 体育 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0126 | controlled-vocabulary | 佛 · 佛教 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0127 | controlled-vocabulary | 俗 · 俗称 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0128 | controlled-vocabulary | 俚 · 俚语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0129 | controlled-vocabulary | 信 · 电信,信息技术 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0130 | controlled-vocabulary | 修 · 修辞 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0131 | controlled-vocabulary | 儒 · 如家 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0132 | controlled-vocabulary | 军 · 军事 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0133 | controlled-vocabulary | 农 · 农业 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0134 | controlled-vocabulary | 冶 · 冶金 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0135 | controlled-vocabulary | 制图 · 制图学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0136 | controlled-vocabulary | 剧 · 戏剧 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0137 | controlled-vocabulary | 副 · 副词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0138 | controlled-vocabulary | 动 · 动物 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0139 | controlled-vocabulary | 动 · 动词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0140 | controlled-vocabulary | 助 · 助词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0141 | controlled-vocabulary | 化 · 化工，化学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0142 | controlled-vocabulary | 医 · 医学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0143 | controlled-vocabulary | 印 · 印刷 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0144 | controlled-vocabulary | 历 · 历法 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0145 | controlled-vocabulary | 口 · 口语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0146 | controlled-vocabulary | 古 · 古代 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0147 | controlled-vocabulary | 古生 · 古生物 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0148 | controlled-vocabulary | 史 · 历史学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0149 | controlled-vocabulary | 叹 · 叹词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0150 | controlled-vocabulary | 名 · 名词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0151 | controlled-vocabulary | 哲 · 哲学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0152 | controlled-vocabulary | 商 · 商业 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0153 | controlled-vocabulary | 喻 · 比喻 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0154 | controlled-vocabulary | 园 · 园业 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0155 | controlled-vocabulary | 地理 · 地理学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0156 | controlled-vocabulary | 地质 · 地质学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0157 | controlled-vocabulary | 基 · 基督教 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0158 | controlled-vocabulary | 外 · 外交 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0159 | controlled-vocabulary | 多口 · 多用于口语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0160 | controlled-vocabulary | 多讽 · 〈多讽〉 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0161 | controlled-vocabulary | 天 · 天文 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0162 | controlled-vocabulary | 套 · 套话 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0163 | controlled-vocabulary | 婉 · 委婉 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0164 | controlled-vocabulary | 宗 · 宗教 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0165 | controlled-vocabulary | 工 · 工程 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0166 | controlled-vocabulary | 工美 · 工艺美术 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0167 | controlled-vocabulary | 常贬 · 经常贬义 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0168 | controlled-vocabulary | 建 · 建筑学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0169 | controlled-vocabulary | 形 · 形容词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0170 | controlled-vocabulary | 影视 · 电影，电视 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0171 | controlled-vocabulary | 微 · 微生物学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0172 | controlled-vocabulary | 心 · 心理学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0173 | controlled-vocabulary | 惯 · 惯用语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0174 | controlled-vocabulary | 成 · 成语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0175 | controlled-vocabulary | 插 · 插入语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0176 | controlled-vocabulary | 摄 · 摄影 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0177 | controlled-vocabulary | 政 · 政治 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0178 | controlled-vocabulary | 教 · 教育 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0179 | controlled-vocabulary | 敬 · 敬语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0180 | controlled-vocabulary | 数 · 数学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0181 | controlled-vocabulary | 数 · 数词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0182 | controlled-vocabulary | 文 · 文学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0183 | controlled-vocabulary | 文 · 文言 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0184 | controlled-vocabulary | 方 · 方言 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0185 | controlled-vocabulary | 无 · 无线电 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0186 | controlled-vocabulary | 旧 · 旧时用语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0187 | controlled-vocabulary | 昆 · 昆虫 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0188 | controlled-vocabulary | 昵 · 昵称 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0189 | controlled-vocabulary | 曲 · 曲艺 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0190 | controlled-vocabulary | 本 · 本义 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0191 | controlled-vocabulary | 机 · 机械 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0192 | controlled-vocabulary | 杂 · 杂技 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0193 | controlled-vocabulary | 材 · 材料学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0194 | controlled-vocabulary | 林 · 林业 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0195 | controlled-vocabulary | 核 · 核能 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0196 | controlled-vocabulary | 棋 · 象棋 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0197 | controlled-vocabulary | 植 · 植物学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0198 | controlled-vocabulary | 歇 · 歇后语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0199 | controlled-vocabulary | 武 · 武术 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0200 | controlled-vocabulary | 民 · 民俗 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0201 | controlled-vocabulary | 气 · 气象 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0202 | controlled-vocabulary | 水 · 水利 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0203 | controlled-vocabulary | 法 · 法律 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0204 | controlled-vocabulary | 测 · 测绘 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0205 | controlled-vocabulary | 渔 · 渔业 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0206 | controlled-vocabulary | 烹 · 烹饪 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0207 | controlled-vocabulary | 熟 · 熟语 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0208 | controlled-vocabulary | 物 · 物理 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0209 | controlled-vocabulary | 生化 · 生物化学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0210 | controlled-vocabulary | 生态 · 生态学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0211 | controlled-vocabulary | 生物 · 生物学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0212 | controlled-vocabulary | 生理 · 生理学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0213 | controlled-vocabulary | 电 · 电器、电学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0214 | controlled-vocabulary | 电子 · 电子 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0215 | controlled-vocabulary | 画 · 中国绘画 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0216 | controlled-vocabulary | 畜 · 畜牧 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0217 | controlled-vocabulary | 直 · 直义 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0218 | controlled-vocabulary | 石化 · 石油化工 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0219 | controlled-vocabulary | 石油 · 石油 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0220 | controlled-vocabulary | 矿 · 矿业 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0221 | controlled-vocabulary | 神 · 神话 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0222 | controlled-vocabulary | 简 · 简略 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0223 | controlled-vocabulary | 粗 · 粗鄙 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0224 | controlled-vocabulary | 素 · 单音语素 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0225 | controlled-vocabulary | 纸 · 造纸 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0226 | controlled-vocabulary | 纺 · 纺织 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0227 | controlled-vocabulary | 经 · 经济学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0228 | controlled-vocabulary | 统 · 统计学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0229 | controlled-vocabulary | 缀 · 词缀 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0230 | controlled-vocabulary | 网 · 网络 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0231 | controlled-vocabulary | 美 · 美术 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0232 | controlled-vocabulary | 考古 · 考古学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0233 | controlled-vocabulary | 舞 · 舞蹈 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0234 | controlled-vocabulary | 航 · 航空,航天,航海 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0235 | controlled-vocabulary | 船 · 造船 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0236 | controlled-vocabulary | 药 · 药学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0237 | controlled-vocabulary | 褒 · 褒义 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0238 | controlled-vocabulary | 解 · 解剖学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0239 | controlled-vocabulary | 计 · 计算机 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0240 | controlled-vocabulary | 讳 · 忌讳 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0241 | controlled-vocabulary | 讽 · 讽刺 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0242 | controlled-vocabulary | 诙 · 诙谐 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0243 | controlled-vocabulary | 语 · 语言学 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0244 | controlled-vocabulary | 谦 · 谦辞 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0245 | controlled-vocabulary | 象 · 象声词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0246 | controlled-vocabulary | 贬 · 贬义 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0247 | controlled-vocabulary | 转 · 转义 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0248 | controlled-vocabulary | 连 · 连词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0249 | controlled-vocabulary | 通 · 通称 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0250 | controlled-vocabulary | 逻 · 逻辑 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0251 | controlled-vocabulary | 道 · 道家 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0252 | controlled-vocabulary | 量 · 量词 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0253 | controlled-vocabulary | 金 · 金融 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0254 | controlled-vocabulary | 音 · 无义音节 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0255 | controlled-vocabulary | 音译 · 音译 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0256 | controlled-vocabulary | 食 · 食品 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0257 | controlled-vocabulary | 鱼 · 鱼类 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0258 | controlled-vocabulary | 鸟 · 鸟类 | | frontend/editorial-panel/tools/real-vocabularies.json:1 |
| UI-0259 | dynamic | 〈${marker.value.replace(/[〈〉&lt;>]/g, '')}〉 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:568 |
| UI-0260 | dynamic | 〈${symbol.replace(/[〈〉&lt;>]/g, '')}〉 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:576 |
| UI-0261 | dynamic | 【${marker.value.replace(/[【】\[\]]/g, '')}】 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:569 |
| UI-0262 | dynamic | 【${symbol.replace(/[【】\[\]]/g, '')}】 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:578 |
| UI-0263 | dynamic | → ∅ E | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1019 |
| UI-0264 | dynamic | → ∅ POS | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1039 |
| UI-0265 | dynamic | → ∅ POS → ∅ S | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1040 |
| UI-0266 | dynamic | → ∅ S | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1032 |
| UI-0267 | dynamic | → E ( | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1019 |
| UI-0268 | dynamic | → POS | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1025 |
| UI-0269 | dynamic | → S | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1019 |
| UI-0270 | dynamic | ${item.label} ${item.displayText \|\| item.target} | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:593 |
| UI-0271 | dynamic | ${label.text} ${label.number} | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:197 |
| UI-0272 | dynamic | ${this.reference().label} ${this.reference().target} | | frontend/editorial-panel/src/app/shared/cross-reference-text.ts:25 |
| UI-0273 | dynamic | ${this.statusLabel(before)} → ${this.statusLabel(after)} | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1725 |
| UI-0274 | dynamic | ${v.firstName} ${v.lastName} | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:119; frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:214 |
| UI-0275 | dynamic | ${values.firstName} ${values.lastName} | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:88 |
| UI-0276 | dynamic | Abbr | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:95; frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:106 |
| UI-0277 | dynamic | Abbr. · 缩略语 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:95 |
| UI-0278 | dynamic | Active · 启用 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:186 |
| UI-0279 | dynamic | Add at least one target. · 请至少添加一个目标。 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:433 |
| UI-0280 | dynamic | Add editor · 添加编辑 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:400 |
| UI-0281 | dynamic | Additional information · 补充资料 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:293 |
| UI-0282 | dynamic | all | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1314 |
| UI-0283 | dynamic | All · 全部 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1314 |
| UI-0284 | dynamic | All editors · 全体编辑 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.ts:79; frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.ts:143 |
| UI-0285 | dynamic | API სერვერთან კავშირი ვერ დამყარდა. | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.ts:151; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:221 |
| UI-0286 | dynamic | Archived | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.ts:106; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:87; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2231; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2251; frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:52 |
| UI-0287 | dynamic | Archived · 已归档 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:87; frontend/editorial-panel/src/app/shared/status-badge/status-badge.ts:15 |
| UI-0288 | dynamic | Assistant Editor | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:126 |
| UI-0289 | dynamic | At least one Pinyin pronunciation is required for publication. · 发布前须至少填写一项拼音。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2162 |
| UI-0290 | dynamic | At least one sense is required for publication. · 发布前须至少填写一个义项。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2186; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2195 |
| UI-0291 | dynamic | Bearer ${freshToken} | | frontend/editorial-panel/src/app/core/interceptors/auth.interceptor.ts:22 |
| UI-0292 | dynamic | Bearer ${token} | | frontend/editorial-panel/src/app/core/interceptors/auth.interceptor.ts:11 |
| UI-0293 | dynamic | Blocked · 已封锁 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:186 |
| UI-0294 | dynamic | cancelled | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:186 |
| UI-0295 | dynamic | Cancelled · 已注销 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:186 |
| UI-0296 | dynamic | Card view · 分组视图 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1287 |
| UI-0297 | dynamic | CE · 汉外翻译编辑 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:338 |
| UI-0298 | dynamic | Check dates · 请检查日期 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.ts:56 |
| UI-0299 | dynamic | Check the entered information. · 请检查填写的信息。 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:301 |
| UI-0300 | dynamic | Chinese explanatory · 汉语释义 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:290 |
| UI-0301 | dynamic | Chinese–English · 汉英 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:289 |
| UI-0302 | dynamic | Chinese–Russian · 汉俄 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:291 |
| UI-0303 | dynamic | Chinese–X Translation Editor | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:124 |
| UI-0304 | dynamic | Choose an image · 请选择图片 | | frontend/editorial-panel/src/app/features/media/media-library.ts:312 |
| UI-0305 | dynamic | CHT-review · 中文审核 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:83; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:36; frontend/editorial-panel/src/app/shared/status-badge/status-badge.ts:11 |
| UI-0306 | dynamic | Collapse · 收起 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1254; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1352 |
| UI-0307 | dynamic | Comment added · 已添加评论 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.ts:111 |
| UI-0308 | dynamic | Comments · 评论 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1734; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1735 |
| UI-0309 | dynamic | Complete all fields; use at least 8 characters. · 请填写所有字段，密码至少8位。 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:148 |
| UI-0310 | dynamic | Complete all required fields. Password: at least 8 characters. · 请填写所有必填项，密码至少8位。 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:205 |
| UI-0311 | dynamic | Complete the required names and valid email. · 请填写姓名和有效邮箱。 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:111 |
| UI-0312 | dynamic | Could not change password. Check the current password. · 无法修改密码，请检查当前密码。 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:168 |
| UI-0313 | dynamic | Could not load editors. · 无法加载编辑列表。 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:177 |
| UI-0314 | dynamic | Could not load messages. · 无法加载消息。 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.ts:182 |
| UI-0315 | dynamic | Could not load notifications. · 无法加载通知。 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.ts:137 |
| UI-0316 | dynamic | Could not load profile. · 无法加载个人信息。 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:65 |
| UI-0317 | dynamic | Could not load work · 无法加载工作统计 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:77 |
| UI-0318 | dynamic | Could not load work statistics. · 无法加载工作统计。 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:77 |
| UI-0319 | dynamic | Could not mark messages as read. · 无法将消息标记为已读。 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.ts:275 |
| UI-0320 | dynamic | Could not mark notification as read. · 无法将通知标记为已读。 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.ts:101 |
| UI-0321 | dynamic | Could not rename image · 无法重命名图片 | | frontend/editorial-panel/src/app/features/media/media-library.ts:307 |
| UI-0322 | dynamic | Could not replace image · 无法替换图片 | | frontend/editorial-panel/src/app/features/media/media-library.ts:327 |
| UI-0323 | dynamic | Could not reset the password. Please retry. · 无法重置密码，请重试。 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:290 |
| UI-0324 | dynamic | Could not save editor. Please retry. · 无法保存编辑，请重试。 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:302 |
| UI-0325 | dynamic | Could not save profile · 无法保存个人信息 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:137 |
| UI-0326 | dynamic | Could not send message. · 无法发送消息。 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.ts:220 |
| UI-0327 | dynamic | dd MMM yyyy, HH:mm | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:153; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1467; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1607; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1856 |
| UI-0328 | dynamic | dd MMMM yyyy | | frontend/editorial-panel/src/app/shared/public-entry-article/public-entry-article.html:180 |
| UI-0329 | dynamic | DE · 副主编 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:337 |
| UI-0330 | dynamic | Definition · 释义 | | frontend/editorial-panel/src/app/shared/inline-rich-field.ts:26 |
| UI-0331 | dynamic | Deputy Editor | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:123 |
| UI-0332 | dynamic | directSenses | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1026 |
| UI-0333 | dynamic | Discard unsaved changes? · 放弃未保存的更改吗？ | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:134 |
| UI-0334 | dynamic | Domain | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:95 |
| UI-0335 | dynamic | Domain · 领域 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:95 |
| UI-0336 | dynamic | E | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:668; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:668 |
| UI-0337 | dynamic | EC · 主编 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:336 |
| UI-0338 | dynamic | Edit · 编辑 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:111 |
| UI-0339 | dynamic | Editor | | frontend/editorial-panel/src/app/core/guards/entry-creator.guard.ts:12; frontend/editorial-panel/src/app/core/models/auth.models.ts:2; frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.ts:127; frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.ts:49; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:71; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2221; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2234; frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:117; frontend/editorial-panel/src/app/layout/app-shell/app-shell.ts:56; frontend/editorial-panel/src/app/layout/app-shell/app-shell.ts:123 |
| UI-0340 | dynamic | Email already exists · 邮箱已存在 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:136 |
| UI-0341 | dynamic | Email already exists, or Supervisor limits would be exceeded. · 邮箱已存在，或主管人数不符合要求。 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:300 |
| UI-0342 | dynamic | Enter at least 1 Chinese character or 2 letters · 至少输入1个汉字或2个字母 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:188 |
| UI-0343 | dynamic | Entry · 词目 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:452; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1737 |
| UI-0344 | dynamic | Entry → ∅ H | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1042; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1043 |
| UI-0345 | dynamic | Entry → ∅ H → ∅ POS | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1044 |
| UI-0346 | dynamic | Entry → ∅ H → ∅ POS → ∅ S | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1045 |
| UI-0347 | dynamic | Entry → H | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1035 |
| UI-0348 | dynamic | Entry content updated · 词目内容已更新 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1729 |
| UI-0349 | dynamic | Entry edited · 编辑词目 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1713 |
| UI-0350 | dynamic | Entry number is invalid. · 词目编号无效。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:912 |
| UI-0351 | dynamic | Entry text updated · 词目内容已修改 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.ts:109 |
| UI-0352 | dynamic | Entry updated · 词目已更新 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.ts:114 |
| UI-0353 | dynamic | Every grammatical group must have a selected part of speech (POS) before publication. · 发布前须为每个语法组选择词性（POS）。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2179 |
| UI-0354 | dynamic | Every homograph must have a grammatical group or a direct sense. · 每个同形词须有语法组或直接义项。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2170 |
| UI-0355 | dynamic | Every sense must have a definition or a valid cross-reference before publication. · 发布前，每个义项须有释义或有效的交叉引用。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2208 |
| UI-0356 | dynamic | examples | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:651 |
| UI-0357 | dynamic | Expand · 展开 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1254; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1352 |
| UI-0358 | dynamic | Find and select the target entry. · 查找并选择目标词目。 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:381 |
| UI-0359 | dynamic | GE · 格文编辑 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:339 |
| UI-0360 | dynamic | GEL-review · 格文审核 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:84; frontend/editorial-panel/src/app/shared/status-badge/status-badge.ts:12 |
| UI-0361 | dynamic | GEL-review · 格鲁吉亚语审核 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:37 |
| UI-0362 | dynamic | Georgian Language Editor | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:125 |
| UI-0363 | dynamic | gramGroups | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1025 |
| UI-0364 | dynamic | Group · 群聊 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:121 |
| UI-0365 | dynamic | H${index + 1} | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:227 |
| UI-0366 | dynamic | Headword is required for publication. · 发布前须填写词目。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2159 |
| UI-0367 | dynamic | HH:mm | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:79; frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:44 |
| UI-0368 | dynamic | Image could not be moved. · 无法移动图片。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:650 |
| UI-0369 | dynamic | Incomplete draft; complete its structure before review · 草稿尚未完成，请在送审前补全结构 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1261 |
| UI-0370 | dynamic | ka_review | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:30 |
| UI-0371 | dynamic | Lang. · 语言 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:95 |
| UI-0372 | dynamic | Loading… · 加载中 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:99 |
| UI-0373 | dynamic | Locate the original link in the text before changing it. · 请先定位原链接。 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:493 |
| UI-0374 | dynamic | Log in · 登录 | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:71 |
| UI-0375 | dynamic | Logging in… · 登录中 | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:71 |
| UI-0376 | dynamic | New Entry · 新建 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:82; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:35; frontend/editorial-panel/src/app/shared/status-badge/status-badge.ts:10 |
| UI-0377 | dynamic | No changes to save. · 内容未更改，无需保存。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1233; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1569 |
| UI-0378 | dynamic | No image selected · 未选择图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:317 |
| UI-0379 | dynamic | Other reference material · 其他参考资料 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:292 |
| UI-0380 | dynamic | Password reset. · 密码已重置。 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:287 |
| UI-0381 | dynamic | Passwords do not match · 两次密码不一致 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:153 |
| UI-0382 | dynamic | Pin · 固定 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1295 |
| UI-0383 | dynamic | pos | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:878 |
| UI-0384 | dynamic | POS | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:878 |
| UI-0385 | dynamic | Preview · 预览 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:111 |
| UI-0386 | dynamic | Private · 私人 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:121 |
| UI-0387 | dynamic | Published | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.ts:106; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:86; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2156; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2231; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2250; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:39; frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:52 |
| UI-0388 | dynamic | Published · 已发布 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:86; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:39; frontend/editorial-panel/src/app/shared/status-badge/status-badge.ts:14 |
| UI-0389 | dynamic | R | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1314 |
| UI-0390 | dynamic | Raw view · 原始文本 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1287 |
| UI-0391 | dynamic | ready | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:35 |
| UI-0392 | dynamic | Ready | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.ts:106; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:85; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2231; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2235; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2238; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:2249; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:38; frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:52 |
| UI-0393 | dynamic | Ready · 待发布 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:85; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:38; frontend/editorial-panel/src/app/shared/status-badge/status-badge.ts:13 |
| UI-0394 | dynamic | Reference material updated · 参考资料已修改 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.ts:112 |
| UI-0395 | dynamic | Reference materials · 参考资料 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1736 |
| UI-0396 | dynamic | Reset password · 重置密码 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:315 |
| UI-0397 | dynamic | Resetting… · 正在重置 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:315 |
| UI-0398 | dynamic | S | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:513 |
| UI-0399 | dynamic | Save · 保存 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:133; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1705; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:114; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:154; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:300 |
| UI-0400 | dynamic | Save your changes before changing the stage. · 更改阶段前，请先保存修改。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1359 |
| UI-0401 | dynamic | Save your changes before moving the image. · 移动图片前请先保存修改。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:616 |
| UI-0402 | dynamic | Save your text changes before moving the image. · 移动图片前请先保存文本修改。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:628 |
| UI-0403 | dynamic | Saved · 已保存 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:131; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.ts:164 |
| UI-0404 | dynamic | Saving… · 保存中 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:133; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1705; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1756; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:114; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:154; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:300; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:400 |
| UI-0405 | dynamic | Send · 发送 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1593; frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:171 |
| UI-0406 | dynamic | Sending… · 发送中 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1593; frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:171 |
| UI-0407 | dynamic | sense | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:516 |
| UI-0408 | dynamic | senses | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:910 |
| UI-0409 | dynamic | Stage · 状态 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:81; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1733 |
| UI-0410 | dynamic | Stage changed · 阶段更改 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1712 |
| UI-0411 | dynamic | Status changed · 状态已更改 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.ts:110 |
| UI-0412 | dynamic | Style | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:95 |
| UI-0413 | dynamic | Style · 语体 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:95 |
| UI-0414 | dynamic | Supervisor | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:127 |
| UI-0415 | dynamic | SV · 主管 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:335 |
| UI-0416 | dynamic | The obsolete link could not be removed. · 无法移除失效链接。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:609 |
| UI-0417 | dynamic | Unable to send message · 无法发送消息 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:327 |
| UI-0418 | dynamic | Unknown editor · 未知编辑 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1434 |
| UI-0419 | dynamic | Unpin · 取消固定 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1295 |
| UI-0420 | dynamic | Upload · 上传 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:332; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1831 |
| UI-0421 | dynamic | Uploading… · 上传中 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:332; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1831 |
| UI-0422 | dynamic | yyyy-MM-dd | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:78; frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:43; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:196 |
| UI-0423 | dynamic | yyyy-MM-dd HH:mm | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:96; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:356; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1969; frontend/editorial-panel/src/app/features/media/media-library.ts:77; frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:134; frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:99 |
| UI-0424 | dynamic | zh_review | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:25 |
| UI-0425 | dynamic | ა.შ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:5 |
| UI-0426 | dynamic | ავტორი არ არის დაფიქსირებული | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:138 |
| UI-0427 | dynamic | არ არის არჩეული | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1028 |
| UI-0428 | dynamic | არაბ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:5 |
| UI-0429 | dynamic | ასევე | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:218 |
| UI-0430 | dynamic | ატვირთვა ნებადართულია | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1771 |
| UI-0431 | dynamic | აღრიცხვა — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:97 |
| UI-0432 | dynamic | აღრიცხვის მონაცემები ვერ ჩაიტვირთა. | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.ts:160 |
| UI-0433 | dynamic | ახ. წ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0434 | dynamic | ახალი მნიშვნელობა | | frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.html:87 |
| UI-0435 | dynamic | ახალი სტატია — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:67 |
| UI-0436 | dynamic | ბერძ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:5 |
| UI-0437 | dynamic | გადაამოწმეთ პინინი და ტრადიციული ფორმები — მნიშვნელობები არ უნდა მეორდებოდეს. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:121; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1219 |
| UI-0438 | dynamic | გადატ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:3 |
| UI-0439 | dynamic | განთავსება არ არის მითითებული | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1859 |
| UI-0440 | dynamic | გერმ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0441 | dynamic | და ა.შ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:3 |
| UI-0442 | dynamic | და მისთ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:3 |
| UI-0443 | dynamic | დაარქივდა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1715 |
| UI-0444 | dynamic | დალინკებულია: ${item.targetEntryLemma \|\| item.target} | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:604 |
| UI-0445 | dynamic | დამატება | | frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.ts:21 |
| UI-0446 | dynamic | დამხმარე მასალის დამატება ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1517 |
| UI-0447 | dynamic | დამხმარე მასალის ჩატვირთვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1807 |
| UI-0448 | dynamic | დამხმარე მასალის წაშლა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1544 |
| UI-0449 | dynamic | დამხმარე რედაქტორი | | frontend/editorial-panel/src/app/core/models/auth.models.ts:25 |
| UI-0450 | dynamic | დასაშვებია მხოლოდ JPEG, PNG ან WebP სურათი. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1611 |
| UI-0451 | dynamic | დიახ | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1528; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1624; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1910 |
| UI-0452 | dynamic | ებრ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:5 |
| UI-0453 | dynamic | ელფოსტა ან პაროლი არასწორია. | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.ts:52 |
| UI-0454 | dynamic | ემატება… | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1681 |
| UI-0455 | dynamic | ერთი მშობლის ქვეშ ერთი და იგივე POS არ უნდა მეორდებოდეს — მნიშვნელობები ერთ POS ჯგუფში დაამატეთ. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1250 |
| UI-0456 | dynamic | ესპ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0457 | dynamic | ვერ დალინკდა | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:605 |
| UI-0458 | dynamic | თქვენი ანგარიში დაბლოკილია. | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.ts:54 |
| UI-0459 | dynamic | თქვენს როლს ახალი სტატიის შექმნის უფლება არ აქვს. | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.ts:46 |
| UI-0460 | dynamic | იაპ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:5 |
| UI-0461 | dynamic | იგივეა, რაც | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:219 |
| UI-0462 | dynamic | ითქმ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:3 |
| UI-0463 | dynamic | ინგ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0464 | dynamic | ინგლისური | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1551 |
| UI-0465 | dynamic | იტალ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0466 | dynamic | იქმნება… | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:37 |
| UI-0467 | dynamic | იშლება… | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1528; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1624; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1910 |
| UI-0468 | dynamic | იხ. | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:217; frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:444 |
| UI-0469 | dynamic | იხ. ანტ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:3; frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:220 |
| UI-0470 | dynamic | იხ. სურ. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:702; frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:3 |
| UI-0471 | dynamic | კომენტარების ჩატვირთვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1791 |
| UI-0472 | dynamic | კომენტარი დაემატა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1714 |
| UI-0473 | dynamic | კომენტარის დამატება ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1432 |
| UI-0474 | dynamic | კომენტარის შეცვლა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1458 |
| UI-0475 | dynamic | კომენტარის წაშლა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1483 |
| UI-0476 | dynamic | კორ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:5 |
| UI-0477 | dynamic | ლათ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:5 |
| UI-0478 | dynamic | მაგ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:3 |
| UI-0479 | dynamic | მანჯურ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:5 |
| UI-0480 | dynamic | მასალის დამატება | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1681 |
| UI-0481 | dynamic | მთავარი — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:48 |
| UI-0482 | dynamic | მთავარი რედაქტორი | | frontend/editorial-panel/src/app/core/models/auth.models.ts:21 |
| UI-0483 | dynamic | მთავარი რედაქტორის მოადგილე | | frontend/editorial-panel/src/app/core/models/auth.models.ts:22 |
| UI-0484 | dynamic | მნიშვნელობა | | frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.ts:20 |
| UI-0485 | dynamic | მომხმარებლები — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:110 |
| UI-0486 | dynamic | მონღ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:5 |
| UI-0487 | dynamic | მოძებნეთ სტატიის მთელ ტექსტში | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.ts:40 |
| UI-0488 | dynamic | მხოლოდ ნახვა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1728; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1771 |
| UI-0489 | dynamic | ნოტიფიკაციები — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:83 |
| UI-0490 | dynamic | პირდაპირი Sense · 义项 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:516 |
| UI-0491 | dynamic | რედაქტირება | | frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.html:87 |
| UI-0492 | dynamic | რედაქტირებადი | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1728 |
| UI-0493 | dynamic | რედაქტორი | | frontend/editorial-panel/src/app/core/models/auth.models.ts:23 |
| UI-0494 | dynamic | რედაქტორო | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:6 |
| UI-0495 | dynamic | რუს. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0496 | dynamic | რუსული | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1553 |
| UI-0497 | dynamic | სანსკრ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0498 | dynamic | საცნობარო მასალის შენახვა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1756 |
| UI-0499 | dynamic | საცნობარო მასალის შენახვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1597 |
| UI-0500 | dynamic | საცნობარო მასალის ჩატვირთვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1820 |
| UI-0501 | dynamic | სელექტების მნიშვნელობები ვერ ჩაიტვირთა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1776 |
| UI-0502 | dynamic | სერვერთან დაკავშირება ვერ მოხერხდა. სცადეთ ხელახლა. | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.ts:55 |
| UI-0503 | dynamic | სიტყვა — ჩინურ-ქართული ლექსიკონი | | frontend/editorial-panel/src/app/app.routes.ts:22 |
| UI-0504 | dynamic | სტატია — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:75 |
| UI-0505 | dynamic | სტატია ამ სათაურით უკვე არსებობს. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1334 |
| UI-0506 | dynamic | სტატია ვერ მოიძებნა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1758 |
| UI-0507 | dynamic | სტატია სხვამ შეცვალა. განაახლეთ მონაცემები და შემდეგ შეინახეთ. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1339 |
| UI-0508 | dynamic | სტატია შეინახა, მაგრამ R1–R5 ვერ შეინახა. ხელახლა დააჭირეთ Save-ს. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1310 |
| UI-0509 | dynamic | სტატია შეიქმნა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1711 |
| UI-0510 | dynamic | სტატიები — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:57 |
| UI-0511 | dynamic | სტატიების სრული სიის ჩატვირთვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.ts:222 |
| UI-0512 | dynamic | სტატიების ჩატვირთვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.ts:152 |
| UI-0513 | dynamic | სტატიის შენახვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1343 |
| UI-0514 | dynamic | სტატიის შექმნა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.ts:47 |
| UI-0515 | dynamic | სტატიის ჩატვირთვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1758 |
| UI-0516 | dynamic | სტატუსის შეცვლა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1395 |
| UI-0517 | dynamic | სუპერვიზორი | | frontend/editorial-panel/src/app/core/models/auth.models.ts:20 |
| UI-0518 | dynamic | სურათები — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:39 |
| UI-0519 | dynamic | სურათების ჩატვირთვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:556; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1862; frontend/editorial-panel/src/app/features/media/media-library.ts:379 |
| UI-0520 | dynamic | სურათი „${item.originalFilename}“ ვერ ჩაიტვირთა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1877 |
| UI-0521 | dynamic | სურათი ვერ გაიხსნა. | | frontend/editorial-panel/src/app/features/media/media-library.ts:392 |
| UI-0522 | dynamic | სურათის ატვირთვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1655 |
| UI-0523 | dynamic | სურათის ზომა უნდა იყოს 5 MB-მდე. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1616 |
| UI-0524 | dynamic | სურათის ჩასმა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:584 |
| UI-0525 | dynamic | სურათის წაშლა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1688 |
| UI-0526 | dynamic | სხვა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1554 |
| UI-0527 | dynamic | სხვა ცვლილება | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1716 |
| UI-0528 | dynamic | ტიბეტ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:5 |
| UI-0529 | dynamic | უცნობი | | frontend/editorial-panel/src/app/shared/status-badge/status-badge.ts:8 |
| UI-0530 | dynamic | ფრან. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0531 | dynamic | ქართული ენის რედაქტორი | | frontend/editorial-panel/src/app/core/models/auth.models.ts:24 |
| UI-0532 | dynamic | შეავსეთ სტატიის სათაური და გადაამოწმეთ ფორმა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1256 |
| UI-0533 | dynamic | შეიყვანეთ სურათის სახელი. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1633 |
| UI-0534 | dynamic | შეიყვანეთ ჩინური სიტყვა ან პინინი | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.ts:40 |
| UI-0535 | dynamic | შენახვისას შემოწმდება | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.ts:605 |
| UI-0536 | dynamic | შესვლა — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:29 |
| UI-0537 | dynamic | შექმნა და გაგრძელება | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:37 |
| UI-0538 | dynamic | ჩამოტვირთვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.ts:88 |
| UI-0539 | dynamic | ჩემი პროფილი — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:103 |
| UI-0540 | dynamic | ჩვეულ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:3 |
| UI-0541 | dynamic | ჩინურ-ქართული ლექსიკონი — Chinese.ge | | frontend/editorial-panel/src/app/app.routes.ts:14 |
| UI-0542 | dynamic | ჩინური | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1552 |
| UI-0543 | dynamic | ცვლილებების ისტორიის ჩატვირთვა ვერ მოხერხდა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:1842 |
| UI-0544 | dynamic | ძვ. წ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0545 | dynamic | ძიება ვერ შესრულდა. სცადეთ ხელახლა. | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.ts:53 |
| UI-0546 | dynamic | წ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0547 | dynamic | წერილები — სარედაქციო პანელი | | frontend/editorial-panel/src/app/app.routes.ts:89 |
| UI-0548 | dynamic | წწ. | | frontend/editorial-panel/src/app/shared/editorial-abbreviations.ts:4 |
| UI-0549 | dynamic | 主管 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:127 |
| UI-0550 | dynamic | 主编 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:122 |
| UI-0551 | dynamic | 副主编 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:123 |
| UI-0552 | dynamic | 助理编辑 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:126 |
| UI-0553 | dynamic | 格文编辑 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:125 |
| UI-0554 | dynamic | 汉俄词典 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:291 |
| UI-0555 | dynamic | 汉外翻译编辑 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.ts:124 |
| UI-0556 | dynamic | 汉英词典 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:289 |
| UI-0557 | dynamic | 现代汉语词典 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.ts:290 |
| UI-0558 | interface | — გრამატიკული ჯგუფები | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1099 |
| UI-0559 | interface | — პირდაპირი POS | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1133 |
| UI-0560 | interface | — პირდაპირი მნიშვნელობები | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1188 |
| UI-0561 | interface | © 2013–2026 Chinese.ge | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:151 |
| UI-0562 | interface | ← ლექსიკონში დაბრუნება | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-entry-page/public-dictionary-entry-page.html:4 |
| UI-0563 | interface | ← მთავარ გვერდზე | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:2 |
| UI-0564 | interface | ↓ Helper Materials · 辅助资料 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:146 |
| UI-0565 | interface | ↓ JSON | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:143 |
| UI-0566 | interface | ↓ R1–R5 JSON · 参考资料 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:149 |
| UI-0567 | interface | ↓ TEI/XML | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:140 |
| UI-0568 | interface | + Example · 添加例句 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:839 |
| UI-0569 | interface | + Homograph · 添加同形词 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1007; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1062 |
| UI-0570 | interface | + POS · 添加词性 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1008; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1122 |
| UI-0571 | interface | ＋ POS · 词性 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1150 |
| UI-0572 | interface | + Sense · 添加义项 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:892; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1009; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1211 |
| UI-0573 | interface | +H | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:953; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1077; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1166 |
| UI-0574 | interface | +POS | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:960; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1085; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1174 |
| UI-0575 | interface | +S | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:967; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1093; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1182 |
| UI-0576 | interface | ● CHT-review · 中文审核 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:105 |
| UI-0577 | interface | ● GEL-review · 格文审核 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:106 |
| UI-0578 | interface | ● Published · 已发布 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:108 |
| UI-0579 | interface | ● Ready · 待发布 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:107 |
| UI-0580 | interface | 8–1024 characters · 8–1024 位字符 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:312 |
| UI-0581 | interface | A+ | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:582; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:634; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:817; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:830; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1269; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1403 |
| UI-0582 | interface | A− | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:581; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:627; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:810; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:829; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1271; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1405 |
| UI-0583 | interface | Access issues? Contact your supervisor · 无法登录？请联系主管 | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:80 |
| UI-0584 | interface | Account status · 账户状态 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:137; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:144; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:285 |
| UI-0585 | interface | Action · 操作 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1963 |
| UI-0586 | interface | Actions | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:153 |
| UI-0587 | interface | Active · 启用 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:145; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:286 |
| UI-0588 | interface | Add · 添加 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:136 |
| UI-0589 | interface | Add editor · 添加编辑 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:256; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:327; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:335 |
| UI-0590 | interface | Add media · 添加媒体 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:209; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:211; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:613 |
| UI-0591 | interface | Add numbered line · 添加带圈编号行 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:603; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:791 |
| UI-0592 | interface | Add sense media · 添加义项媒体 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:614 |
| UI-0593 | interface | Add target · 添加目标 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:232 |
| UI-0594 | interface | Additional score | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:52; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:29 |
| UI-0595 | interface | Additional score · 附加分 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:38 |
| UI-0596 | interface | All editors · 全体编辑 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:46; frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:91 |
| UI-0597 | interface | All editors · 全部编辑 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:113 |
| UI-0598 | interface | All eligible · 全部可导出 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:104 |
| UI-0599 | interface | ALL ENTRIES | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:4 |
| UI-0600 | interface | At least 8 characters · 至少 8 个字符 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:143 |
| UI-0601 | interface | Audit trail | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1946 |
| UI-0602 | interface | Author · 上传者 | | frontend/editorial-panel/src/app/features/media/media-library.ts:35 |
| UI-0603 | interface | Author · 作者 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:18; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:19 |
| UI-0604 | interface | Author · 作者: | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:352 |
| UI-0605 | interface | Blocked · 已封锁 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:146; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:287 |
| UI-0606 | interface | Cancel · 取消 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:25; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:68; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:115; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:374; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:404; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1883; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:301; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:401; frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:137; frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:247 |
| UI-0607 | interface | Cancelled · 已注销 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:147; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:288 |
| UI-0608 | interface | Change stage · 更改状态 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:407 |
| UI-0609 | interface | Change the entry stage? | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:390 |
| UI-0610 | interface | Changes apply to every linked entry. · 更改将应用于所有关联词目。 | | frontend/editorial-panel/src/app/features/media/media-library.ts:115 |
| UI-0611 | interface | Chinese example · 中文例句 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:695; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:696; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:709 |
| UI-0612 | interface | Chinese name · 中文姓名 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:94; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:16; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:350 |
| UI-0613 | interface | Chinese word · 中文词语 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:194 |
| UI-0614 | interface | Chinese.ge | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:6; frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:6; frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-entry-page/public-dictionary-entry-page.html:3; frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:8 |
| UI-0615 | interface | Choose image · 选择图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:299; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:305; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1783 |
| UI-0616 | interface | Clear filters · 清除筛选 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:57; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:58 |
| UI-0617 | interface | Close · 关闭 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:340; frontend/editorial-panel/src/app/features/media/media-library.ts:147; frontend/editorial-panel/src/app/features/media/media-library.ts:160; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:101; frontend/editorial-panel/src/app/shared/inline-entry-text.ts:122; frontend/editorial-panel/src/app/shared/inline-rich-field.ts:11 |
| UI-0618 | interface | Comment · 评论 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:583; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:642; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:825; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:831 |
| UI-0619 | interface | Comment on this definition · 评论此释义 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:640 |
| UI-0620 | interface | Comment on this example · 评论此例句 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:823 |
| UI-0621 | interface | Comments · 评论 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1243 |
| UI-0622 | interface | Comments · 评论 იტვირთება… | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1416 |
| UI-0623 | interface | Comments · 评论 ჯერ არ არის. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1556 |
| UI-0624 | interface | Confirm · 确认 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1875 |
| UI-0625 | interface | Confirm new password · 确认新密码 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:146 |
| UI-0626 | interface | Conversations · 会话列表 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:9 |
| UI-0627 | interface | Cover image · 封面图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1811 |
| UI-0628 | interface | Created | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:151 |
| UI-0629 | interface | Current password · 当前密码 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:131 |
| UI-0630 | interface | DATABASE DOWNLOAD | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:96 |
| UI-0631 | interface | Database download · 数据库下载 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:94 |
| UI-0632 | interface | Date | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:59; frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:24 |
| UI-0633 | interface | Date · 日期 | | frontend/editorial-panel/src/app/features/media/media-library.ts:39 |
| UI-0634 | interface | Date and time · 日期和时间 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1960 |
| UI-0635 | interface | Decrease font · 缩小字体 | | frontend/editorial-panel/src/app/shared/panel-font-control.ts:24 |
| UI-0636 | interface | Decrease text size · 缩小字号 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:581; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:624; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:807; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:829 |
| UI-0637 | interface | Definition · 释义 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:536 |
| UI-0638 | interface | e.g. 学习 · 例如 学习 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:198 |
| UI-0639 | interface | Edit · 修改 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:205 |
| UI-0640 | interface | Edit · 编辑 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:119; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1279; frontend/editorial-panel/src/app/features/media/media-library.ts:85 |
| UI-0641 | interface | Edit editor · 修改编辑 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:262 |
| UI-0642 | interface | Edit link · 编辑链接 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:45 |
| UI-0643 | interface | Edit marker · 编辑标记 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:21 |
| UI-0644 | interface | Edit target · 编辑目标 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:163 |
| UI-0645 | interface | Editor | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:50; frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:60; frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:25; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:116 |
| UI-0646 | interface | Editor · 编辑 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:112; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:26; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:27; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1961; frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:38 |
| UI-0647 | interface | Editor · 编辑: | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:355 |
| UI-0648 | interface | Editor login · 编辑登录 | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:3 |
| UI-0649 | interface | Editor profile · 编辑资料 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:8 |
| UI-0650 | interface | EDITORIAL PANEL · 编辑平台 | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:8 |
| UI-0651 | interface | EDITORIAL TEAM | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:106 |
| UI-0652 | interface | Editorial team · 编辑团队 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:72; frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:73 |
| UI-0653 | interface | EDITORIAL WORK | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:44 |
| UI-0654 | interface | Email · 邮箱 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:19 |
| UI-0655 | interface | Email address · 电子邮箱 | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:17; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:100 |
| UI-0656 | interface | Email address · 电子邮箱 * | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:357 |
| UI-0657 | interface | Enter definition · 请输入释义 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:543; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:560 |
| UI-0658 | interface | Entries | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:17; frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:53; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:27 |
| UI-0659 | interface | Entries · 词目 | | frontend/editorial-panel/src/app/features/media/media-library.ts:38 |
| UI-0660 | interface | Entries · 词目数量 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:36 |
| UI-0661 | interface | Entry | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:26 |
| UI-0662 | interface | Entry · 词目 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:349; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:421 |
| UI-0663 | interface | Entry · 词目: | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:393 |
| UI-0664 | interface | Entry → gramGrp | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1098 |
| UI-0665 | interface | Entry → pos | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1132 |
| UI-0666 | interface | Entry → sense | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1187 |
| UI-0667 | interface | Entry content search · 词目全文检索 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:39 |
| UI-0668 | interface | ENTRY EDITOR · 词目编辑 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:79 |
| UI-0669 | interface | Entry markers · 词目标记 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:934 |
| UI-0670 | interface | Entry media | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1768 |
| UI-0671 | interface | Entry-wide Style, Domain and links · 词目级语体、领域和链接 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:934 |
| UI-0672 | interface | Example tools · 例句工具 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:682 |
| UI-0673 | interface | Find and select the target entry · 查找并选择目标词目 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:218 |
| UI-0674 | interface | First name · 名 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:82; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:13 |
| UI-0675 | interface | First name · 名 * | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:338 |
| UI-0676 | interface | First page · 首页 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:119 |
| UI-0677 | interface | Font size · 字号 | | frontend/editorial-panel/src/app/shared/panel-font-control.ts:11; frontend/editorial-panel/src/app/shared/panel-font-control.ts:12 |
| UI-0678 | interface | From · 起始日期 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:120 |
| UI-0679 | interface | Georgian translation · 格文译文 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:736; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:737; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:756 |
| UI-0680 | interface | gramGrp | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1099 |
| UI-0681 | interface | H — ჰომოგრაფი · POS — მეტყველების ნაწილი · S — მნიშვნელობა · E — მაგალითი | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:485 |
| UI-0682 | interface | Headword · 词目 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:441; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:445 |
| UI-0683 | interface | Helper materials · 辅助资料 იტვირთება… | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1600 |
| UI-0684 | interface | Helper materials · 辅助资料 ჯერ არ არის. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1648 |
| UI-0685 | interface | History · 历史 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:362 |
| UI-0686 | interface | History · 历史 იტვირთება… | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1954 |
| UI-0687 | interface | Home · 主页 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:9; frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:10 |
| UI-0688 | interface | Homograph · 同形词 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:984 |
| UI-0689 | interface | Homograph name · 同形词名称 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:984 |
| UI-0690 | interface | Homograph tools · 同形词工具 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:993 |
| UI-0691 | interface | Image · 图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:618 |
| UI-0692 | interface | Image name · 图片名称 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:310; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1798; frontend/editorial-panel/src/app/features/media/media-library.ts:117 |
| UI-0693 | interface | Image preview · 图片预览 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1780; frontend/editorial-panel/src/app/features/media/media-library.ts:152; frontend/editorial-panel/src/app/shared/inline-entry-text.ts:113; frontend/editorial-panel/src/app/shared/inline-rich-field.ts:11 |
| UI-0694 | interface | Increase font · 放大字体 | | frontend/editorial-panel/src/app/shared/panel-font-control.ts:16 |
| UI-0695 | interface | Increase text size · 放大字号 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:582; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:631; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:814; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:830 |
| UI-0696 | interface | Internal editorial material · 仅供编辑使用 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1247 |
| UI-0697 | interface | Its definitions and examples will also be removed. Changes apply only after Save. · 同时删除其释义和例句；保存后生效。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:21 |
| UI-0698 | interface | JPEG, PNG, WebP · Max. · 最大 5 MB | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:298 |
| UI-0699 | interface | JPEG, PNG, WebP · მაქს. 5 MB | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1784 |
| UI-0700 | interface | Last modified | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:50 |
| UI-0701 | interface | Last modified · 最后修改时间 (UTC) | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:152 |
| UI-0702 | interface | Last name · 姓 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:88; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:14 |
| UI-0703 | interface | Last name · 姓 * | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:344 |
| UI-0704 | interface | Last page · 末页 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:153 |
| UI-0705 | interface | Link · 链接 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:114 |
| UI-0706 | interface | Link targets · 链接目标 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:156 |
| UI-0707 | interface | Loading… · 加载中 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:9; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:68; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:256; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1319; frontend/editorial-panel/src/app/features/media/media-library.ts:30; frontend/editorial-panel/src/app/features/media/media-library.ts:172; frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:67; frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:32; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:35; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:160 |
| UI-0708 | interface | LOG IN | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:12 |
| UI-0709 | interface | Log out · 退出登录 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:118; frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:119 |
| UI-0710 | interface | Main navigation · 主导航 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:2 |
| UI-0711 | interface | Main score | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:51; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:28 |
| UI-0712 | interface | Main score · 主分 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:37 |
| UI-0713 | interface | Manage · 管理 | | frontend/editorial-panel/src/app/features/media/media-library.ts:40 |
| UI-0714 | interface | Manage image · 管理图片 | | frontend/editorial-panel/src/app/features/media/media-library.ts:110; frontend/editorial-panel/src/app/features/media/media-library.ts:114 |
| UI-0715 | interface | Media · 图片库 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:53; frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:54 |
| UI-0716 | interface | Media · 媒体 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:425 |
| UI-0717 | interface | Media · 媒体 იტვირთება… | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1841 |
| UI-0718 | interface | Media · 媒体 ჯერ არ არის | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1933 |
| UI-0719 | interface | MEDIA LIBRARY | | frontend/editorial-panel/src/app/features/media/media-library.ts:15 |
| UI-0720 | interface | Message · 消息 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:46 |
| UI-0721 | interface | MESSAGES | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:3 |
| UI-0722 | interface | Messages · 站内消息 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:18; frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:19 |
| UI-0723 | interface | Move / reattach · 移动或重新关联 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1897 |
| UI-0724 | interface | Move image · 移动图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:223 |
| UI-0725 | interface | Move target down · 下移目标 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:178 |
| UI-0726 | interface | Move target up · 上移目标 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:170 |
| UI-0727 | interface | Move this image to the selected cursor position? · 将此图片移动到所选光标位置？ | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:216 |
| UI-0728 | interface | My account · 我的账户 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:107; frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:108 |
| UI-0729 | interface | MY WORK | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:16 |
| UI-0730 | interface | MY WORK · 我的工作 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:30 |
| UI-0731 | interface | Name · 名称 | | frontend/editorial-panel/src/app/features/media/media-library.ts:36 |
| UI-0732 | interface | New · 新消息 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:26 |
| UI-0733 | interface | New Entry · 新建词条 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:43; frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:44 |
| UI-0734 | interface | New password · 新密码 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:138; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:307 |
| UI-0735 | interface | No conversations · 暂无会话 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:109 |
| UI-0736 | interface | No editors · 暂无编辑 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:226 |
| UI-0737 | interface | No entries found · 未找到词目 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:102 |
| UI-0738 | interface | No history · 暂无历史 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1986 |
| UI-0739 | interface | No notifications · 暂无通知 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:74 |
| UI-0740 | interface | NOTIFICATIONS | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:3 |
| UI-0741 | interface | Notifications · 通知 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:30; frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:31 |
| UI-0742 | interface | Notifications list · 通知列表 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:9 |
| UI-0743 | interface | OK · 确定 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:142 |
| UI-0744 | interface | Omitted levels are shown with ∅ · 省略层级以 ∅ 表示 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:486 |
| UI-0745 | interface | Only unread · 仅未读 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:33; frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:17 |
| UI-0746 | interface | Optional · 选填 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:97; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:110; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:353; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:384 |
| UI-0747 | interface | Password · 密码 | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:30 |
| UI-0748 | interface | PERSONAL INFORMATION | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:78 |
| UI-0749 | interface | Personal information · 个人信息 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:76 |
| UI-0750 | interface | Pin · 固定 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1412 |
| UI-0751 | interface | Pinyin · 拼音 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:457 |
| UI-0752 | interface | Pinyin · 拼音 (1–6) | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:461 |
| UI-0753 | interface | Place the cursor in Chinese or Georgian text, then insert an image · 先定位光标，再插入图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:797 |
| UI-0754 | interface | pos | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1133 |
| UI-0755 | interface | POS · 词性 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:870; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:872 |
| UI-0756 | interface | POS tools · 词性工具 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:909 |
| UI-0757 | interface | Preview · 预览 | | frontend/editorial-panel/src/app/features/media/media-library.ts:37 |
| UI-0758 | interface | Private message · 私人消息 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:41; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:43; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1432; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1448 |
| UI-0759 | interface | QUICK VIEW | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:83 |
| UI-0760 | interface | Quick view · 快速查看 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:82 |
| UI-0761 | interface | R1–R5 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1725 |
| UI-0762 | interface | R1–R5 შეინახება სტატიის Save ღილაკით. კომენტარებისა და დამხმარე მასალებისთვის ჯერ შეინახეთ სტატია. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1224 |
| UI-0763 | interface | R1–R5 შენახულია · 已保存 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1259 |
| UI-0764 | interface | Reference material · 参考资料 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1726 |
| UI-0765 | interface | Reference materials · 参考资料 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1235 |
| UI-0766 | interface | Reference type · 参照类型 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:145 |
| UI-0767 | interface | Remember me · 记住我 | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:69 |
| UI-0768 | interface | Remove block · 删除区块 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:27 |
| UI-0769 | interface | Remove example · 删除例句 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:675 |
| UI-0770 | interface | Remove homograph · 删除同形词 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:17; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1018 |
| UI-0771 | interface | Remove image · 删除图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:179 |
| UI-0772 | interface | Remove marker · 删除标记 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:26 |
| UI-0773 | interface | Remove obsolete link; keep image · 移除失效链接并保留图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1887 |
| UI-0774 | interface | Remove POS · 删除词性 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:902 |
| UI-0775 | interface | Remove target · 移除目标 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:185 |
| UI-0776 | interface | Remove this homograph? · 删除此同形词？ | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:19 |
| UI-0777 | interface | Remove this obsolete link and keep the image in the library? · 移除此失效链接并将图片保留在媒体库中？ | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1866 |
| UI-0778 | interface | Replace image · 替换图片 | | frontend/editorial-panel/src/app/features/media/media-library.ts:132 |
| UI-0779 | interface | Replace in all entries · 替换所有关联图片 | | frontend/editorial-panel/src/app/features/media/media-library.ts:142 |
| UI-0780 | interface | Reply · 回复 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1465 |
| UI-0781 | interface | Retry · 重试 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:9 |
| UI-0782 | interface | Role · 角色 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:119; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:126; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:273 |
| UI-0783 | interface | Role · 角色 * | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:366 |
| UI-0784 | interface | Save · 保存 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:140; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:26 |
| UI-0785 | interface | Save link · 保存链接 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:246 |
| UI-0786 | interface | Save name · 保存名称 | | frontend/editorial-panel/src/app/features/media/media-library.ts:128 |
| UI-0787 | interface | Save reference materials · 保存参考资料 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1389 |
| UI-0788 | interface | Search · 搜索 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:252; frontend/editorial-panel/src/app/features/media/media-library.ts:24 |
| UI-0789 | interface | Search · 查找 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:79; frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:85 |
| UI-0790 | interface | Search images · 搜索图片 | | frontend/editorial-panel/src/app/features/media/media-library.ts:23 |
| UI-0791 | interface | Search results · 搜索结果 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:91 |
| UI-0792 | interface | Search within reference materials · 在参考资料中查找 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1301 |
| UI-0793 | interface | Searching… · 正在查找… | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:203 |
| UI-0794 | interface | Section · 区域 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1962 |
| UI-0795 | interface | SECURITY | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:127 |
| UI-0796 | interface | Security · 安全 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:125 |
| UI-0797 | interface | Selected conversation · 当前会话 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:117 |
| UI-0798 | interface | Selected image · 已选图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:319 |
| UI-0799 | interface | Send · 发送 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:60 |
| UI-0800 | interface | sense | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1188 |
| UI-0801 | interface | Sense · 义项 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:512 |
| UI-0802 | interface | Sense tools · 义项工具 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:532 |
| UI-0803 | interface | Show structure · 显示结构 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:102 |
| UI-0804 | interface | Stage | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:16; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:26 |
| UI-0805 | interface | Stage · 状态 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:103; frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:43; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:35 |
| UI-0806 | interface | Stage change · 状态更改 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:388 |
| UI-0807 | interface | STAGE CHANGE · 阶段变更 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:85 |
| UI-0808 | interface | Start a conversation · 开始会话 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:141 |
| UI-0809 | interface | Start structure · 选择结构 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:946; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1070; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1159 |
| UI-0810 | interface | STATISTICS | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:3 |
| UI-0811 | interface | Statistics · 统计 | | frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:62; frontend/editorial-panel/src/app/layout/app-shell/app-shell.html:63 |
| UI-0812 | interface | Supervisor · 主管 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:99; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:275; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:295; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:391 |
| UI-0813 | interface | SV | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:99; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:7 |
| UI-0814 | interface | Temporary password · 临时密码 * | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:374 |
| UI-0815 | interface | Temporary password must be changed after first sign-in · 首次登录后须修改临时密码 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:396 |
| UI-0816 | interface | The original text block is missing. · 原文本块不存在。 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1863 |
| UI-0817 | interface | This action will be recorded in History · 此操作将记录在历史中 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:401 |
| UI-0818 | interface | To · 截止日期 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:127 |
| UI-0819 | interface | Total · 合计 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:61 |
| UI-0820 | interface | Total · 总计 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:32; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:73 |
| UI-0821 | interface | Traditional form · 繁体 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:468 |
| UI-0822 | interface | Traditional form · 繁体字 (0–3) | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:471 |
| UI-0823 | interface | Unread | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:61 |
| UI-0824 | interface | Unread · 未读 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:59 |
| UI-0825 | interface | Unresolved target · 未解析目标 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:161 |
| UI-0826 | interface | Upload new · 上传新图 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:233 |
| UI-0827 | interface | Use existing · 使用已有图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:240 |
| UI-0828 | interface | Value · 值 | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:129 |
| UI-0829 | interface | WeChat · 微信 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:21 |
| UI-0830 | interface | WeChat account · 微信账号 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:107; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:381 |
| UI-0831 | interface | Word · 词语 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:38 |
| UI-0832 | interface | Write a comment · 撰写评论 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1582; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1583; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1666 |
| UI-0833 | interface | Write a message · 输入消息 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:146; frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:151 |
| UI-0834 | interface | ავტომატურად დალაგებულია სტატუსითა და თარიღით | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:98 |
| UI-0835 | interface | ავტორი / ბოლო რედაქტორი | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:122 |
| UI-0836 | interface | არა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1537; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1633; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1917 |
| UI-0837 | interface | არჩევის გაუქმება | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1822 |
| UI-0838 | interface | ატვირთული სურათები არ მოიძებნა. | | frontend/editorial-panel/src/app/features/media/media-library.ts:92 |
| UI-0839 | interface | აქ ჩანს ყველა განახლებული სტატია, გარდა ახალი სტატიის სტატუსისა. | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:8 |
| UI-0840 | interface | ახალი სტატია | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:12; frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:31 |
| UI-0841 | interface | ახალი სტატიებიც შედის | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:69 |
| UI-0842 | interface | ახალი სტატიის სტატუსის შეცვლის შემდეგ ის აქ გამოჩნდება. | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:115 |
| UI-0843 | interface | ახალი სტატიის შექმნა | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:5 |
| UI-0844 | interface | ახალი ჩანაწერი | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:4 |
| UI-0845 | interface | ბოლო ცვლილებები | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:95 |
| UI-0846 | interface | ბოლოს განახლდა | | frontend/editorial-panel/src/app/shared/public-entry-article/public-entry-article.html:179 |
| UI-0847 | interface | გამოსაქვეყნებელი | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:36 |
| UI-0848 | interface | განთავსება | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1805 |
| UI-0849 | interface | განმარტებებსა და მაგალითებში დამთხვევის ძიება | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:71 |
| UI-0850 | interface | გაუქმება | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:35; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1490; frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.html:108 |
| UI-0851 | interface | გაუქმება · 取消 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:195 |
| UI-0852 | interface | გახსნა | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:126 |
| UI-0853 | interface | გუნდი | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:143 |
| UI-0854 | interface | დანართი | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1813 |
| UI-0855 | interface | დახურვა | | frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.html:90 |
| UI-0856 | interface | დიდი ჩინურ-ქართული ლექსიკონი | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:8 |
| UI-0857 | interface | დიდი ჩინურ-ქართული ონლაინლექსიკონი | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:152 |
| UI-0858 | interface | ელოდება რედაქტორს | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:31 |
| UI-0859 | interface | ენა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1657 |
| UI-0860 | interface | ეს მნიშვნელობა უკვე დამატებულია. | | frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.html:30; frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.html:105 |
| UI-0861 | interface | ზუსტად და გასაგებად. | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:15 |
| UI-0862 | interface | ინგლისური | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1660 |
| UI-0863 | interface | ინლაინ ნიშნები | | frontend/editorial-panel/src/app/shared/public-entry-article/public-entry-article.html:23 |
| UI-0864 | interface | იტვირთება… | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1850 |
| UI-0865 | interface | იძებნება… | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:72; frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:88 |
| UI-0866 | interface | იხ. სურ. | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:148 |
| UI-0867 | interface | კონფლიქტი დაფიქსირდა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1711 |
| UI-0868 | interface | ლექსიკონი | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:127 |
| UI-0869 | interface | ლექსიკონში ძიება | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:61 |
| UI-0870 | interface | მაგ. 为 | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:20 |
| UI-0871 | interface | მასალა იტვირთება… | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1733 |
| UI-0872 | interface | მდგომარეობა | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:124 |
| UI-0873 | interface | მედიის მისაბმელად ჯერ შეინახეთ სტატია და ეს ბლოკი, შემდეგ გახსენით მედიის ღილაკი. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:213 |
| UI-0874 | interface | მზადაა | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:34 |
| UI-0875 | interface | მთავარ გვერდზე დაბრუნება | | frontend/editorial-panel/src/app/shared/coming-soon-page/coming-soon-page.ts:14 |
| UI-0876 | interface | მისია | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:135 |
| UI-0877 | interface | მიუთითეთ სწორი ელფოსტა. | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:26 |
| UI-0878 | interface | მოდული მზადდება | | frontend/editorial-panel/src/app/shared/coming-soon-page/coming-soon-page.ts:11 |
| UI-0879 | interface | მომხმარებლის ხედი | | frontend/editorial-panel/src/app/shared/entry-preview-modal/entry-preview-modal.html:10 |
| UI-0880 | interface | მოძებნეთ სიტყვა სათაურით ან იპოვეთ სასურველი ფრაზა ლექსიკონის მთელ ტექსტში. | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:17 |
| UI-0881 | interface | მოძებნეთ ჩინური სიტყვა… | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:49 |
| UI-0882 | interface | ნამდვილად წავშალოთ Helper materials · 辅助资料? | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1617 |
| UI-0883 | interface | ნამდვილად წავშალოთ კომენტარი? | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1521 |
| UI-0884 | interface | პაროლი აუცილებელია. | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:60 |
| UI-0885 | interface | რედაქტირება | | frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.html:56 |
| UI-0886 | interface | რთული დაწერილობა | | frontend/editorial-panel/src/app/shared/public-entry-article/public-entry-article.html:11 |
| UI-0887 | interface | რუსული | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1661 |
| UI-0888 | interface | სათაურით ძიება | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:52 |
| UI-0889 | interface | სათაურისა და პინინის დასაწყისით ძიება | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:69 |
| UI-0890 | interface | სამუშაო დაფა | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:4 |
| UI-0891 | interface | სამუშაო პროცესში | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:26 |
| UI-0892 | interface | საწყის ეტაპზე აუცილებელია მხოლოდ ჩინური სიტყვა. სტატია შეიქმნება ნაცრისფერი სტატუსით. | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:6 |
| UI-0893 | interface | სიტყვა | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:123; frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:15 |
| UI-0894 | interface | სიტყვით ძიება | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:33 |
| UI-0895 | interface | სიტყვის მითითება აუცილებელია. | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:25 |
| UI-0896 | interface | სტატია არ არსებობს ან ჯერ არ არის გამოქვეყნებული. | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-entry-page/public-dictionary-entry-page.html:13 |
| UI-0897 | interface | სტატია ვერ მოიძებნა | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-entry-page/public-dictionary-entry-page.html:12 |
| UI-0898 | interface | სტატია იტვირთება… | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:74; frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-entry-page/public-dictionary-entry-page.html:9 |
| UI-0899 | interface | სტატიას დაურთეთ პირველი ილუსტრაცია. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1934 |
| UI-0900 | interface | სტატიები გადის ჩინური და ქართული ენის რედაქტორების მრავალსაფეხურიან შემოწმებას. | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:144 |
| UI-0901 | interface | სტატიები იტვირთება | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:107 |
| UI-0902 | interface | სტატიების სტატისტიკა | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:17 |
| UI-0903 | interface | სტატიის Media · 媒体 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1769 |
| UI-0904 | interface | სტატიის განმარტება ჯერ არ არის დამატებული. | | frontend/editorial-panel/src/app/shared/public-entry-article/public-entry-article.html:174 |
| UI-0905 | interface | სტატიის გახსნა | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:158 |
| UI-0906 | interface | სტატიის სექციები | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:415 |
| UI-0907 | interface | სტატიის სტრუქტურა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:480 |
| UI-0908 | interface | სტატიის სტრუქტურა · Structure | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:481 |
| UI-0909 | interface | სტატიის ჩანაწერები | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1229 |
| UI-0910 | interface | სტატიის ძიება | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:43 |
| UI-0911 | interface | სტატიის წინასწარი ნახვა | | frontend/editorial-panel/src/app/shared/entry-preview-modal/entry-preview-modal.html:11 |
| UI-0912 | interface | სტატუსის შეცვლა · Stage · 状态 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:84 |
| UI-0913 | interface | სულ ბაზაში | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:19 |
| UI-0914 | interface | სურათი ამ სტატიიდან ამოვშალოთ? სხვა გამოყენების ადგილებში დარჩება. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:181 |
| UI-0915 | interface | სურათი არ მოიძებნა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:273 |
| UI-0916 | interface | სურათის დასახელება · 图片名称 | | frontend/editorial-panel/src/app/features/media/media-library.ts:22 |
| UI-0917 | interface | სურათის სათაური | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:315; frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1803 |
| UI-0918 | interface | სურათის სახელით ძებნა · 搜索图片 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:249 |
| UI-0919 | interface | სცადეთ სხვა სიტყვა ან გადართეთ ძიების რეჟიმი. | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:116 |
| UI-0920 | interface | სხვა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1662 |
| UI-0921 | interface | სხვა რედაქტორმა სტატია თქვენ შემდეგ შეცვალა. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1712 |
| UI-0922 | interface | ტექსტით ძიება | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:46 |
| UI-0923 | interface | ტიპი | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:122 |
| UI-0924 | interface | უახლესი ვერსიის ჩატვირთვა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1714 |
| UI-0925 | interface | უწყვეტად განახლებადი ჩინურ-ქართული ლექსიკონი სიტყვებით, განმარტებებითა და ცოცხალი მაგალითებით. | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:129 |
| UI-0926 | interface | ქართული სინოლოგიის ციფრული სივრცე | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:14 |
| UI-0927 | interface | ქართული შემოწმება | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:29 |
| UI-0928 | interface | ყველა სტატუსი | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:21 |
| UI-0929 | interface | შედეგი ვერ მოიძებნა | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:115 |
| UI-0930 | interface | შემდეგი ეტაპი | | frontend/editorial-panel/src/app/shared/coming-soon-page/coming-soon-page.ts:10 |
| UI-0931 | interface | შენახვა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1483; frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.html:109 |
| UI-0932 | interface | შეუნახავი ცვლილებები გაქვთ | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1697 |
| UI-0933 | interface | შეცვლა | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1518 |
| UI-0934 | interface | შინაარსში | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1812 |
| UI-0935 | interface | ჩაწერეთ Helper materials · 辅助资料… | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1672 |
| UI-0936 | interface | ჩინურ-ქართული სიტყვა-სტატია | | frontend/editorial-panel/src/app/shared/public-entry-article/public-entry-article.html:5 |
| UI-0937 | interface | ჩინური | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1659 |
| UI-0938 | interface | ჩინური ენითა და კულტურით დაინტერესებულ ადამიანებს გავუმარტივოთ სწავლისა და თარგმნის პროცესი. | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:137 |
| UI-0939 | interface | ჩინური სათაური ან სიტყვათშეთანხმება | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:23 |
| UI-0940 | interface | ჩინური სიტყვა — ქართულად, | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:15 |
| UI-0941 | interface | ჩინური შემოწმება | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:24 |
| UI-0942 | interface | ცვლილებები შენახულია. | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1695 |
| UI-0943 | interface | ცვლილებების History · 历史 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1947 |
| UI-0944 | interface | ცვლილების თარიღი | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:125 |
| UI-0945 | interface | ცვლილებული სტატიები ჯერ არ არის | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:114 |
| UI-0946 | interface | ძიება | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:64 |
| UI-0947 | interface | ძიებაზე დაბრუნება | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-entry-page/public-dictionary-entry-page.html:14 |
| UI-0948 | interface | ძიების გასუფთავება | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:58 |
| UI-0949 | interface | ძიების რეჟიმი | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:21 |
| UI-0950 | interface | ძიების შედეგები | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:68; frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:84 |
| UI-0951 | interface | წავშალოთ? | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:1903 |
| UI-0952 | interface | წაშლა | | frontend/editorial-panel/src/app/shared/editorial-decorations/editorial-decorations.html:60; frontend/editorial-panel/src/app/shared/repeatable-text-list/repeatable-text-list.html:65 |
| UI-0953 | interface | წაშლა · 删除 | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:188 |
| UI-0954 | interface | წინასწარი ნახვის დახურვა | | frontend/editorial-panel/src/app/shared/entry-preview-modal/entry-preview-modal.html:13 |
| UI-0955 | interface | ხელახლა ცდა | | frontend/editorial-panel/src/app/features/dashboard/dashboard-page/dashboard-page.html:104 |
| UI-0956 | interface | ჯერ არ გამოჩნდება მთავარ სიაში | | frontend/editorial-panel/src/app/features/entries/create-entry-page/create-entry-page.html:31 |
| UI-0957 | interface | 个人信息 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:78 |
| UI-0958 | interface | 主分 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:51; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:28 |
| UI-0959 | interface | 全部词目 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:4 |
| UI-0960 | interface | 最后修改时间 | | frontend/editorial-panel/src/app/features/entries/entries-list-page/entries-list-page.html:50 |
| UI-0961 | interface | 创建时间 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:151 |
| UI-0962 | interface | 媒体库 | | frontend/editorial-panel/src/app/features/media/media-library.ts:15 |
| UI-0963 | interface | 安全 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:127 |
| UI-0964 | interface | 快速查看 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:83 |
| UI-0965 | interface | 我的工作 | | frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:16 |
| UI-0966 | interface | 操作 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:153 |
| UI-0967 | interface | 数据库下载 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:96 |
| UI-0968 | interface | 日期 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:59; frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:24 |
| UI-0969 | interface | 未读 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:61 |
| UI-0970 | interface | 水 | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:3 |
| UI-0971 | interface | 汉 | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-entry-page/public-dictionary-entry-page.html:3; frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:7 |
| UI-0972 | interface | 状态 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:16; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:26 |
| UI-0973 | interface | 登录 | | frontend/editorial-panel/src/app/features/auth/login-page/login-page.html:13 |
| UI-0974 | interface | 确定要更改词条阶段吗？ | | frontend/editorial-panel/src/app/features/entries/entry-detail-page/entry-detail-page.html:390 |
| UI-0975 | interface | 站内消息 | | frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:3 |
| UI-0976 | interface | 竹 | | frontend/editorial-panel/src/app/features/public-dictionary/public-dictionary-page/public-dictionary-page.html:2 |
| UI-0977 | interface | 统计 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:3 |
| UI-0978 | interface | 编辑 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:50; frontend/editorial-panel/src/app/features/messages/messages-page/messages-page.html:60; frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:25; frontend/editorial-panel/src/app/features/users/users-page/users-page.html:116 |
| UI-0979 | interface | 编辑团队 | | frontend/editorial-panel/src/app/features/users/users-page/users-page.html:106 |
| UI-0980 | interface | 编辑工作 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:44 |
| UI-0981 | interface | 词目 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:26 |
| UI-0982 | interface | 词目数量 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:17; frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:53; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:27 |
| UI-0983 | interface | 通知 | | frontend/editorial-panel/src/app/features/notifications/notifications-page/notifications-page.html:3 |
| UI-0984 | interface | 附加分 | | frontend/editorial-panel/src/app/features/accounting/accounting-page/accounting-page.html:52; frontend/editorial-panel/src/app/features/profile/profile-page/profile-page.html:29 |
