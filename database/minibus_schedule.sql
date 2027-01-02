-- Расписание маршруток, вариант 9
-- Схема и данные выгружены из SQL Server средствами SQL Server Management Objects.
-- Перед запуском создайте пустую базу minibus_schedule.
USE [minibus_schedule]
GO
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
/****** Object:  Table [dbo].[drivers]    Script Date: 02.01.2027 21:21:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[drivers](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[full_name] [nvarchar](200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[license_issued_on] [date] NOT NULL,
	[created_at] [datetime2](7) NOT NULL,
	[updated_at] [datetime2](7) NULL,
	[deleted_at] [datetime2](7) NULL,
 CONSTRAINT [PK_drivers] PRIMARY KEY CLUSTERED
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[drivers] ADD  DEFAULT (sysutcdatetime()) FOR [created_at]
GO
/****** Object:  Table [dbo].[manufacturers]    Script Date: 02.01.2027 21:21:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[manufacturers](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [nvarchar](120) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[country] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[created_at] [datetime2](7) NOT NULL,
	[updated_at] [datetime2](7) NULL,
	[deleted_at] [datetime2](7) NULL,
 CONSTRAINT [PK_manufacturers] PRIMARY KEY CLUSTERED
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_manufacturers_name_country]    Script Date: 02.01.2027 21:21:28 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_manufacturers_name_country] ON [dbo].[manufacturers]
(
	[name] ASC,
	[country] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[manufacturers] ADD  DEFAULT (sysutcdatetime()) FOR [created_at]
GO
/****** Object:  Table [dbo].[owners]    Script Date: 02.01.2027 21:21:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[owners](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[full_name] [nvarchar](200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[created_at] [datetime2](7) NOT NULL,
	[updated_at] [datetime2](7) NULL,
	[deleted_at] [datetime2](7) NULL,
 CONSTRAINT [PK_owners] PRIMARY KEY CLUSTERED
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[owners] ADD  DEFAULT (sysutcdatetime()) FOR [created_at]
GO
/****** Object:  Table [dbo].[stops]    Script Date: 02.01.2027 21:21:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[stops](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [nvarchar](160) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[created_at] [datetime2](7) NOT NULL,
	[updated_at] [datetime2](7) NULL,
	[deleted_at] [datetime2](7) NULL,
 CONSTRAINT [PK_stops] PRIMARY KEY CLUSTERED
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[stops] ADD  DEFAULT (sysutcdatetime()) FOR [created_at]
GO
/****** Object:  Table [dbo].[vehicle_models]    Script Date: 02.01.2027 21:21:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[vehicle_models](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [nvarchar](120) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[manufacturer_id] [int] NOT NULL,
	[created_at] [datetime2](7) NOT NULL,
	[updated_at] [datetime2](7) NULL,
	[deleted_at] [datetime2](7) NULL,
 CONSTRAINT [PK_vehicle_models] PRIMARY KEY CLUSTERED
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_vehicle_models_manufacturer_id_name]    Script Date: 02.01.2027 21:21:28 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_vehicle_models_manufacturer_id_name] ON [dbo].[vehicle_models]
(
	[manufacturer_id] ASC,
	[name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[vehicle_models] ADD  DEFAULT (sysutcdatetime()) FOR [created_at]
GO
ALTER TABLE [dbo].[vehicle_models]  WITH CHECK ADD  CONSTRAINT [FK_vehicle_models_manufacturers_manufacturer_id] FOREIGN KEY([manufacturer_id])
REFERENCES [dbo].[manufacturers] ([id])
GO
ALTER TABLE [dbo].[vehicle_models] CHECK CONSTRAINT [FK_vehicle_models_manufacturers_manufacturer_id]
GO
/****** Object:  Table [dbo].[minibuses]    Script Date: 02.01.2027 21:21:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[minibuses](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[number] [nvarchar](24) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[route_number] [nvarchar](24) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[owner_id] [int] NOT NULL,
	[driver_id] [int] NOT NULL,
	[vehicle_model_id] [int] NOT NULL,
	[production_year] [int] NOT NULL,
	[produced_on] [date] NULL,
	[fare] [numeric](12, 2) NOT NULL,
	[created_at] [datetime2](7) NOT NULL,
	[updated_at] [datetime2](7) NULL,
	[deleted_at] [datetime2](7) NULL,
 CONSTRAINT [PK_minibuses] PRIMARY KEY CLUSTERED
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_minibuses_driver_id]    Script Date: 02.01.2027 21:21:28 ******/
CREATE NONCLUSTERED INDEX [IX_minibuses_driver_id] ON [dbo].[minibuses]
(
	[driver_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_minibuses_number]    Script Date: 02.01.2027 21:21:28 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_minibuses_number] ON [dbo].[minibuses]
(
	[number] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_minibuses_owner_id]    Script Date: 02.01.2027 21:21:28 ******/
CREATE NONCLUSTERED INDEX [IX_minibuses_owner_id] ON [dbo].[minibuses]
(
	[owner_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_minibuses_route_number]    Script Date: 02.01.2027 21:21:28 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_minibuses_route_number] ON [dbo].[minibuses]
(
	[route_number] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_minibuses_vehicle_model_id]    Script Date: 02.01.2027 21:21:28 ******/
CREATE NONCLUSTERED INDEX [IX_minibuses_vehicle_model_id] ON [dbo].[minibuses]
(
	[vehicle_model_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[minibuses] ADD  DEFAULT (sysutcdatetime()) FOR [created_at]
GO
ALTER TABLE [dbo].[minibuses]  WITH CHECK ADD  CONSTRAINT [FK_minibuses_drivers_driver_id] FOREIGN KEY([driver_id])
REFERENCES [dbo].[drivers] ([id])
GO
ALTER TABLE [dbo].[minibuses] CHECK CONSTRAINT [FK_minibuses_drivers_driver_id]
GO
ALTER TABLE [dbo].[minibuses]  WITH CHECK ADD  CONSTRAINT [FK_minibuses_owners_owner_id] FOREIGN KEY([owner_id])
REFERENCES [dbo].[owners] ([id])
GO
ALTER TABLE [dbo].[minibuses] CHECK CONSTRAINT [FK_minibuses_owners_owner_id]
GO
ALTER TABLE [dbo].[minibuses]  WITH CHECK ADD  CONSTRAINT [FK_minibuses_vehicle_models_vehicle_model_id] FOREIGN KEY([vehicle_model_id])
REFERENCES [dbo].[vehicle_models] ([id])
GO
ALTER TABLE [dbo].[minibuses] CHECK CONSTRAINT [FK_minibuses_vehicle_models_vehicle_model_id]
GO
ALTER TABLE [dbo].[minibuses]  WITH CHECK ADD  CONSTRAINT [ck_minibuses_fare] CHECK  (([fare]>=(0)))
GO
ALTER TABLE [dbo].[minibuses] CHECK CONSTRAINT [ck_minibuses_fare]
GO
ALTER TABLE [dbo].[minibuses]  WITH CHECK ADD  CONSTRAINT [ck_minibuses_numbers] CHECK  ((Trim([number])<>'' AND Trim([route_number])<>''))
GO
ALTER TABLE [dbo].[minibuses] CHECK CONSTRAINT [ck_minibuses_numbers]
GO
ALTER TABLE [dbo].[minibuses]  WITH CHECK ADD  CONSTRAINT [ck_minibuses_production] CHECK  (([production_year]>=(1) AND [production_year]<=(9999) AND ([produced_on] IS NULL OR datepart(year,[produced_on])=[production_year])))
GO
ALTER TABLE [dbo].[minibuses] CHECK CONSTRAINT [ck_minibuses_production]
GO
/****** Object:  Table [dbo].[routes]    Script Date: 02.01.2027 21:21:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[routes](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[minibus_id] [int] NOT NULL,
	[direction] [int] NOT NULL,
	[created_at] [datetime2](7) NOT NULL,
	[updated_at] [datetime2](7) NULL,
	[deleted_at] [datetime2](7) NULL,
 CONSTRAINT [PK_routes] PRIMARY KEY CLUSTERED
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_routes_minibus_id_direction]    Script Date: 02.01.2027 21:21:28 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_routes_minibus_id_direction] ON [dbo].[routes]
(
	[minibus_id] ASC,
	[direction] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[routes] ADD  DEFAULT (sysutcdatetime()) FOR [created_at]
GO
ALTER TABLE [dbo].[routes]  WITH CHECK ADD  CONSTRAINT [FK_routes_minibuses_minibus_id] FOREIGN KEY([minibus_id])
REFERENCES [dbo].[minibuses] ([id])
GO
ALTER TABLE [dbo].[routes] CHECK CONSTRAINT [FK_routes_minibuses_minibus_id]
GO
ALTER TABLE [dbo].[routes]  WITH CHECK ADD  CONSTRAINT [ck_routes_direction] CHECK  (([direction]=(2) OR [direction]=(1)))
GO
ALTER TABLE [dbo].[routes] CHECK CONSTRAINT [ck_routes_direction]
GO
/****** Object:  Table [dbo].[route_stops]    Script Date: 02.01.2027 21:21:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[route_stops](
	[route_id] [int] NOT NULL,
	[position] [smallint] NOT NULL,
	[stop_id] [int] NOT NULL,
	[created_at] [datetime2](7) NOT NULL,
	[updated_at] [datetime2](7) NULL,
	[deleted_at] [datetime2](7) NULL,
 CONSTRAINT [PK_route_stops] PRIMARY KEY CLUSTERED
(
	[route_id] ASC,
	[position] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_route_stops_stop_id]    Script Date: 02.01.2027 21:21:28 ******/
CREATE NONCLUSTERED INDEX [IX_route_stops_stop_id] ON [dbo].[route_stops]
(
	[stop_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[route_stops] ADD  DEFAULT (sysutcdatetime()) FOR [created_at]
GO
ALTER TABLE [dbo].[route_stops]  WITH CHECK ADD  CONSTRAINT [FK_route_stops_routes_route_id] FOREIGN KEY([route_id])
REFERENCES [dbo].[routes] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[route_stops] CHECK CONSTRAINT [FK_route_stops_routes_route_id]
GO
ALTER TABLE [dbo].[route_stops]  WITH CHECK ADD  CONSTRAINT [FK_route_stops_stops_stop_id] FOREIGN KEY([stop_id])
REFERENCES [dbo].[stops] ([id])
GO
ALTER TABLE [dbo].[route_stops] CHECK CONSTRAINT [FK_route_stops_stops_stop_id]
GO
ALTER TABLE [dbo].[route_stops]  WITH CHECK ADD  CONSTRAINT [ck_route_stops_position] CHECK  (([position]>=(1) AND [position]<=(10)))
GO
ALTER TABLE [dbo].[route_stops] CHECK CONSTRAINT [ck_route_stops_position]
GO
/****** Object:  Table [dbo].[trips]    Script Date: 02.01.2027 21:21:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[trips](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[route_id] [int] NOT NULL,
	[service_date] [date] NOT NULL,
	[number] [int] NOT NULL,
	[driver_id] [int] NOT NULL,
	[fare] [numeric](12, 2) NOT NULL,
	[created_at] [datetime2](7) NOT NULL,
	[updated_at] [datetime2](7) NULL,
	[deleted_at] [datetime2](7) NULL,
 CONSTRAINT [PK_trips] PRIMARY KEY CLUSTERED
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_trips_driver_id]    Script Date: 02.01.2027 21:21:28 ******/
CREATE NONCLUSTERED INDEX [IX_trips_driver_id] ON [dbo].[trips]
(
	[driver_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_trips_route_id]    Script Date: 02.01.2027 21:21:28 ******/
CREATE NONCLUSTERED INDEX [IX_trips_route_id] ON [dbo].[trips]
(
	[route_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [ux_trips_service_date_number_active]    Script Date: 02.01.2027 21:21:28 ******/
CREATE UNIQUE NONCLUSTERED INDEX [ux_trips_service_date_number_active] ON [dbo].[trips]
(
	[service_date] ASC,
	[number] ASC
)
WHERE ([deleted_at] IS NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[trips] ADD  DEFAULT (sysutcdatetime()) FOR [created_at]
GO
ALTER TABLE [dbo].[trips]  WITH CHECK ADD  CONSTRAINT [FK_trips_drivers_driver_id] FOREIGN KEY([driver_id])
REFERENCES [dbo].[drivers] ([id])
GO
ALTER TABLE [dbo].[trips] CHECK CONSTRAINT [FK_trips_drivers_driver_id]
GO
ALTER TABLE [dbo].[trips]  WITH CHECK ADD  CONSTRAINT [FK_trips_routes_route_id] FOREIGN KEY([route_id])
REFERENCES [dbo].[routes] ([id])
GO
ALTER TABLE [dbo].[trips] CHECK CONSTRAINT [FK_trips_routes_route_id]
GO
ALTER TABLE [dbo].[trips]  WITH CHECK ADD  CONSTRAINT [ck_trips_fare] CHECK  (([fare]>=(0)))
GO
ALTER TABLE [dbo].[trips] CHECK CONSTRAINT [ck_trips_fare]
GO
ALTER TABLE [dbo].[trips]  WITH CHECK ADD  CONSTRAINT [ck_trips_number] CHECK  (([number]>(0)))
GO
ALTER TABLE [dbo].[trips] CHECK CONSTRAINT [ck_trips_number]
GO
/****** Object:  Table [dbo].[trip_stops]    Script Date: 02.01.2027 21:21:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[trip_stops](
	[trip_id] [int] NOT NULL,
	[position] [smallint] NOT NULL,
	[stop_id] [int] NOT NULL,
	[planned_arrival] [datetime2](7) NOT NULL,
	[actual_arrival] [datetime2](7) NULL,
	[boarded_passengers] [int] NULL,
	[created_at] [datetime2](7) NOT NULL,
	[updated_at] [datetime2](7) NULL,
	[deleted_at] [datetime2](7) NULL,
 CONSTRAINT [PK_trip_stops] PRIMARY KEY CLUSTERED
(
	[trip_id] ASC,
	[position] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_trip_stops_stop_id]    Script Date: 02.01.2027 21:21:28 ******/
CREATE NONCLUSTERED INDEX [IX_trip_stops_stop_id] ON [dbo].[trip_stops]
(
	[stop_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[trip_stops] ADD  DEFAULT (sysutcdatetime()) FOR [created_at]
GO
ALTER TABLE [dbo].[trip_stops]  WITH CHECK ADD  CONSTRAINT [FK_trip_stops_stops_stop_id] FOREIGN KEY([stop_id])
REFERENCES [dbo].[stops] ([id])
GO
ALTER TABLE [dbo].[trip_stops] CHECK CONSTRAINT [FK_trip_stops_stops_stop_id]
GO
ALTER TABLE [dbo].[trip_stops]  WITH CHECK ADD  CONSTRAINT [FK_trip_stops_trips_trip_id] FOREIGN KEY([trip_id])
REFERENCES [dbo].[trips] ([id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[trip_stops] CHECK CONSTRAINT [FK_trip_stops_trips_trip_id]
GO
ALTER TABLE [dbo].[trip_stops]  WITH CHECK ADD  CONSTRAINT [ck_trip_stops_boarded] CHECK  (([boarded_passengers]>=(0)))
GO
ALTER TABLE [dbo].[trip_stops] CHECK CONSTRAINT [ck_trip_stops_boarded]
GO
ALTER TABLE [dbo].[trip_stops]  WITH CHECK ADD  CONSTRAINT [ck_trip_stops_position] CHECK  (([position]>=(1) AND [position]<=(10)))
GO
ALTER TABLE [dbo].[trip_stops] CHECK CONSTRAINT [ck_trip_stops_position]
GO
SET IDENTITY_INSERT [dbo].[drivers] ON
GO
INSERT [dbo].[drivers] ([id], [full_name], [license_issued_on], [created_at], [updated_at], [deleted_at]) VALUES (1, N'Сидоров Петр Михайлович', CAST(N'1990-04-01' AS Date), CAST(N'2027-01-02T18:19:53.5605435' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[drivers] ([id], [full_name], [license_issued_on], [created_at], [updated_at], [deleted_at]) VALUES (2, N'Любимов Евгений Михайлович', CAST(N'1991-04-01' AS Date), CAST(N'2027-01-02T18:19:53.5605435' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[drivers] OFF
GO
SET IDENTITY_INSERT [dbo].[manufacturers] ON
GO
INSERT [dbo].[manufacturers] ([id], [name], [country], [created_at], [updated_at], [deleted_at]) VALUES (1, N'ГАЗ', N'Россия', CAST(N'2027-01-02T18:19:53.5605435' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[manufacturers] ([id], [name], [country], [created_at], [updated_at], [deleted_at]) VALUES (2, N'Мерседес', N'Германия', CAST(N'2027-01-02T18:19:53.5605435' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[manufacturers] OFF
GO
SET IDENTITY_INSERT [dbo].[owners] ON
GO
INSERT [dbo].[owners] ([id], [full_name], [created_at], [updated_at], [deleted_at]) VALUES (1, N'Иванов Иван Иванович', CAST(N'2027-01-02T18:19:53.5597494' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[owners] OFF
GO
SET IDENTITY_INSERT [dbo].[stops] ON
GO
INSERT [dbo].[stops] ([id], [name], [created_at], [updated_at], [deleted_at]) VALUES (1, N'Победы', CAST(N'2027-01-02T18:19:53.5697207' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[stops] ([id], [name], [created_at], [updated_at], [deleted_at]) VALUES (2, N'Калинина', CAST(N'2027-01-02T18:19:53.5697207' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[stops] ([id], [name], [created_at], [updated_at], [deleted_at]) VALUES (3, N'Не указана в первичных данных', CAST(N'2027-01-02T18:19:53.5697207' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[stops] OFF
GO
SET IDENTITY_INSERT [dbo].[vehicle_models] ON
GO
INSERT [dbo].[vehicle_models] ([id], [name], [manufacturer_id], [created_at], [updated_at], [deleted_at]) VALUES (1, N'Марка 1', 1, CAST(N'2027-01-02T18:19:53.5630742' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[vehicle_models] ([id], [name], [manufacturer_id], [created_at], [updated_at], [deleted_at]) VALUES (2, N'Марка 2', 2, CAST(N'2027-01-02T18:19:53.5630742' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[vehicle_models] OFF
GO
SET IDENTITY_INSERT [dbo].[minibuses] ON
GO
INSERT [dbo].[minibuses] ([id], [number], [route_number], [owner_id], [driver_id], [vehicle_model_id], [production_year], [produced_on], [fare], [created_at], [updated_at], [deleted_at]) VALUES (1, N'1', N'1', 1, 1, 1, 2007, NULL, CAST(18.00 AS Numeric(12, 2)), CAST(N'2027-01-02T18:19:53.5697207' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[minibuses] ([id], [number], [route_number], [owner_id], [driver_id], [vehicle_model_id], [production_year], [produced_on], [fare], [created_at], [updated_at], [deleted_at]) VALUES (2, N'2', N'2', 1, 2, 2, 2010, NULL, CAST(20.00 AS Numeric(12, 2)), CAST(N'2027-01-02T18:19:53.5697207' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[minibuses] OFF
GO
SET IDENTITY_INSERT [dbo].[routes] ON
GO
INSERT [dbo].[routes] ([id], [minibus_id], [direction], [created_at], [updated_at], [deleted_at]) VALUES (1, 1, 1, CAST(N'2027-01-02T18:19:53.5717272' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[routes] ([id], [minibus_id], [direction], [created_at], [updated_at], [deleted_at]) VALUES (2, 1, 2, CAST(N'2027-01-02T18:19:53.5717272' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[routes] ([id], [minibus_id], [direction], [created_at], [updated_at], [deleted_at]) VALUES (3, 2, 1, CAST(N'2027-01-02T18:19:53.5717272' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[routes] ([id], [minibus_id], [direction], [created_at], [updated_at], [deleted_at]) VALUES (4, 2, 2, CAST(N'2027-01-02T18:19:53.5717272' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[routes] OFF
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (1, 1, 1, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (1, 2, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (1, 3, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (1, 4, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (1, 5, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (1, 6, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (1, 7, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (1, 8, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (1, 9, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (1, 10, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (2, 1, 1, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (2, 2, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (2, 3, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (2, 4, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (2, 5, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (2, 6, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (2, 7, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (2, 8, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (2, 9, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (2, 10, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (3, 1, 2, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (3, 2, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (3, 3, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (3, 4, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (3, 5, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (3, 6, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (3, 7, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (3, 8, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (3, 9, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (3, 10, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (4, 1, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (4, 2, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (4, 3, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (4, 4, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (4, 5, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (4, 6, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (4, 7, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (4, 8, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (4, 9, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[route_stops] ([route_id], [position], [stop_id], [created_at], [updated_at], [deleted_at]) VALUES (4, 10, 3, CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[trips] ON
GO
INSERT [dbo].[trips] ([id], [route_id], [service_date], [number], [driver_id], [fare], [created_at], [updated_at], [deleted_at]) VALUES (1, 1, CAST(N'2016-05-10' AS Date), 1, 1, CAST(18.00 AS Numeric(12, 2)), CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[trips] ([id], [route_id], [service_date], [number], [driver_id], [fare], [created_at], [updated_at], [deleted_at]) VALUES (2, 2, CAST(N'2016-05-10' AS Date), 2, 1, CAST(18.00 AS Numeric(12, 2)), CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[trips] ([id], [route_id], [service_date], [number], [driver_id], [fare], [created_at], [updated_at], [deleted_at]) VALUES (3, 3, CAST(N'2016-05-10' AS Date), 3, 2, CAST(20.00 AS Numeric(12, 2)), CAST(N'2027-01-02T18:19:53.5767259' AS DateTime2), NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[trips] OFF
GO
INSERT [dbo].[trip_stops] ([trip_id], [position], [stop_id], [planned_arrival], [actual_arrival], [boarded_passengers], [created_at], [updated_at], [deleted_at]) VALUES (1, 1, 1, CAST(N'2016-05-10T10:10:00.0000000' AS DateTime2), CAST(N'2016-05-10T10:12:00.0000000' AS DateTime2), 3, CAST(N'2027-01-02T18:19:53.5847300' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[trip_stops] ([trip_id], [position], [stop_id], [planned_arrival], [actual_arrival], [boarded_passengers], [created_at], [updated_at], [deleted_at]) VALUES (2, 1, 1, CAST(N'2016-05-10T18:00:00.0000000' AS DateTime2), CAST(N'2016-05-10T17:56:00.0000000' AS DateTime2), 5, CAST(N'2027-01-02T18:19:53.5847300' AS DateTime2), NULL, NULL)
GO
INSERT [dbo].[trip_stops] ([trip_id], [position], [stop_id], [planned_arrival], [actual_arrival], [boarded_passengers], [created_at], [updated_at], [deleted_at]) VALUES (3, 1, 2, CAST(N'2016-05-10T15:26:00.0000000' AS DateTime2), CAST(N'2016-05-10T15:26:00.0000000' AS DateTime2), 0, CAST(N'2027-01-02T18:19:53.5847300' AS DateTime2), NULL, NULL)
GO
/****** Object:  Trigger [dbo].[set_timestamps_drivers]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[set_timestamps_drivers] ON [dbo].[drivers]
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(deleted_at) OR UPDATE(updated_at) RETURN;
    UPDATE t SET updated_at = SYSUTCDATETIME()
    FROM dbo.drivers t JOIN inserted i ON t.id = i.id;
END;
GO
ALTER TABLE [dbo].[drivers] ENABLE TRIGGER [set_timestamps_drivers]
GO
/****** Object:  Trigger [dbo].[set_timestamps_manufacturers]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[set_timestamps_manufacturers] ON [dbo].[manufacturers]
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(deleted_at) OR UPDATE(updated_at) RETURN;
    UPDATE t SET updated_at = SYSUTCDATETIME()
    FROM dbo.manufacturers t JOIN inserted i ON t.id = i.id;
END;
GO
ALTER TABLE [dbo].[manufacturers] ENABLE TRIGGER [set_timestamps_manufacturers]
GO
/****** Object:  Trigger [dbo].[set_timestamps_owners]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[set_timestamps_owners] ON [dbo].[owners]
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(deleted_at) OR UPDATE(updated_at) RETURN;
    UPDATE t SET updated_at = SYSUTCDATETIME()
    FROM dbo.owners t JOIN inserted i ON t.id = i.id;
END;
GO
ALTER TABLE [dbo].[owners] ENABLE TRIGGER [set_timestamps_owners]
GO
/****** Object:  Trigger [dbo].[set_timestamps_stops]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[set_timestamps_stops] ON [dbo].[stops]
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(deleted_at) OR UPDATE(updated_at) RETURN;
    UPDATE t SET updated_at = SYSUTCDATETIME()
    FROM dbo.stops t JOIN inserted i ON t.id = i.id;
END;
GO
ALTER TABLE [dbo].[stops] ENABLE TRIGGER [set_timestamps_stops]
GO
/****** Object:  Trigger [dbo].[set_timestamps_vehicle_models]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[set_timestamps_vehicle_models] ON [dbo].[vehicle_models]
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(deleted_at) OR UPDATE(updated_at) RETURN;
    UPDATE t SET updated_at = SYSUTCDATETIME()
    FROM dbo.vehicle_models t JOIN inserted i ON t.id = i.id;
END;
GO
ALTER TABLE [dbo].[vehicle_models] ENABLE TRIGGER [set_timestamps_vehicle_models]
GO
/****** Object:  Trigger [dbo].[set_timestamps_minibuses]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[set_timestamps_minibuses] ON [dbo].[minibuses]
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(deleted_at) OR UPDATE(updated_at) RETURN;
    UPDATE t SET updated_at = SYSUTCDATETIME()
    FROM dbo.minibuses t JOIN inserted i ON t.id = i.id;
END;
GO
ALTER TABLE [dbo].[minibuses] ENABLE TRIGGER [set_timestamps_minibuses]
GO
/****** Object:  Trigger [dbo].[set_timestamps_routes]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[set_timestamps_routes] ON [dbo].[routes]
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(deleted_at) OR UPDATE(updated_at) RETURN;
    UPDATE t SET updated_at = SYSUTCDATETIME()
    FROM dbo.routes t JOIN inserted i ON t.id = i.id;
END;
GO
ALTER TABLE [dbo].[routes] ENABLE TRIGGER [set_timestamps_routes]
GO
/****** Object:  Trigger [dbo].[set_timestamps_route_stops]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[set_timestamps_route_stops] ON [dbo].[route_stops]
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(deleted_at) OR UPDATE(updated_at) RETURN;
    UPDATE t SET updated_at = SYSUTCDATETIME()
    FROM dbo.route_stops t JOIN inserted i ON t.route_id = i.route_id AND t.position = i.position;
END;
GO
ALTER TABLE [dbo].[route_stops] ENABLE TRIGGER [set_timestamps_route_stops]
GO
/****** Object:  Trigger [dbo].[check_trip_assignment]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[check_trip_assignment] ON [dbo].[trips]
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT (UPDATE(route_id) OR UPDATE(service_date) OR UPDATE(driver_id))
        RETURN;
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN dbo.routes r ON r.id = i.route_id
        JOIN dbo.minibuses m ON m.id = r.minibus_id
        WHERE m.produced_on IS NULL OR i.service_date < m.produced_on
           OR i.service_date > DATEADD(year, 10, m.produced_on)
    )
        THROW 50001, N'Недопустимый возраст маршрутки на дату рейса', 1;
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN dbo.drivers d ON d.id = i.driver_id
        WHERE i.service_date <= DATEADD(year, 3, d.license_issued_on)
    )
        THROW 50002, N'Недостаточный стаж водителя на дату рейса', 1;
END;
GO
ALTER TABLE [dbo].[trips] ENABLE TRIGGER [check_trip_assignment]
GO
/****** Object:  Trigger [dbo].[set_timestamps_trips]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[set_timestamps_trips] ON [dbo].[trips]
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(deleted_at) OR UPDATE(updated_at) RETURN;
    UPDATE t SET updated_at = SYSUTCDATETIME()
    FROM dbo.trips t JOIN inserted i ON t.id = i.id;
END;
GO
ALTER TABLE [dbo].[trips] ENABLE TRIGGER [set_timestamps_trips]
GO
/****** Object:  Trigger [dbo].[set_timestamps_trip_stops]    Script Date: 02.01.2027 21:21:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[set_timestamps_trip_stops] ON [dbo].[trip_stops]
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(deleted_at) OR UPDATE(updated_at) RETURN;
    UPDATE t SET updated_at = SYSUTCDATETIME()
    FROM dbo.trip_stops t JOIN inserted i ON t.trip_id = i.trip_id AND t.position = i.position;
END;
GO
ALTER TABLE [dbo].[trip_stops] ENABLE TRIGGER [set_timestamps_trip_stops]
GO
