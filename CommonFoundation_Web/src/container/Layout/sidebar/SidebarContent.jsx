import React, { useState, useEffect } from "react";
import SidebarLink from "./SidebarLink";
import SidebarCategory from "./SidebarCategory";
import routes from "../../../applications/CommonFoundation/CFRoutes";
import { connect } from "react-redux";

const SidebarContent = (props) => {
  const { onClick, sidebarCollapse } = props;
  const hideSidebar = () => {
    onClick();
  };

  const [favouriteListItems, setFavouriteListItems] = useState([]);

  useEffect(() => {
    let currentRoutes = [];
    routes.forEach((route) => {
      props.currentFavouritesList.forEach((ScreenId) => {
        if (ScreenId === route.screenId) {
          currentRoutes.push({ ...route, isFavouriteListItem: true });
        }
      });
    });
    setFavouriteListItems([...currentRoutes]);
  }, [props.currentFavouritesList]);

  return (
    <div className="sidebar__content">
      <ul className="sidebar__block">
        {/*hard Coded check to render favourite list only in commonFoundation application*/}
        {props.isFavouriteList && props.isFavouriteList === true ? (
          <SidebarCategory
            title="Favorites"
            icon={<i className="fas fa-book" />}
            sidebarCollapse={sidebarCollapse}
          >
            {favouriteListItems.map((SideBarElement, index) => {
              return (
                <SidebarLink
                  key={index}
                  title={SideBarElement.title}
                  route={{
                    pathname: SideBarElement.route,
                    state: { name: SideBarElement.name },
                  }}
                  onClick={hideSidebar}
                  item={SideBarElement}
                  {...props}
                />
              );
            })}
          </SidebarCategory>
        ) : (
          ""
        )}

        {props.MENUITEMS.map((item, index) => {
          return item.type === "link" ? (
            <SidebarLink
              key={index}
              title={item.title}
              icon={item.icon}
              route={{
                pathname: item.path,
                state: { name: item.name },
              }}
              onClick={hideSidebar}
              item={item}
              {...props}
            />
          ) : item.type === "category" && item.subMenu.length > 0 ? (
            <SidebarCategory
              key={index}
              title={item.title}
              icon={item.icon}
              sidebarCollapse={sidebarCollapse}
            >
              {item.subMenu.map((SideBarElement, index) => (
                <SidebarLink
                  key={index}
                  title={SideBarElement.title}
                  value={SideBarElement.value}
                  reportName={SideBarElement.reportName}
                  route={{
                    pathname: SideBarElement.route,
                    state: { name: SideBarElement.name },
                  }}
                  onClick={hideSidebar}
                  item={SideBarElement}
                  setDropdownPosition={props.setDropdownPosition}
                  {...props}
                />
              ))}
                {item.subMenuCategory && item.subMenuCategory.subMenu.length > 0 ? (
                  <SidebarCategory
                    key={index}
                    title={item.subMenuCategory.title}
                    // icon={item.subMenuCategory.icon}
                    sidebarCollapse={sidebarCollapse}
                  >
                    {item.subMenuCategory.subMenu.map((SideBarElement, index) => (
                      <SidebarLink
                        key={index}
                        title={SideBarElement.title}
                        value={SideBarElement.value}
                        reportName={SideBarElement.reportName}
                        route={{
                          pathname: SideBarElement.route,
                          state: { name: SideBarElement.name },
                        }}
                        onClick={hideSidebar}
                        item={SideBarElement}
                        setDropdownPosition={props.setDropdownPosition}
                        {...props}
                      />
                    ))}
                  </SidebarCategory>
                ) : ("")}
            </SidebarCategory>
          ) : item.type === "staticLinks" ? (
            item.subMenu.map((SideBarElement, index) => (
              <SidebarLink
                key={index}
                title={SideBarElement.title}
                icon={SideBarElement.icon}
                route={{
                  pathname: SideBarElement.route,
                  state: { name: SideBarElement.name },
                }}
                onClick={hideSidebar}
                item={SideBarElement}
                {...props}
              />
            ))
          ) : (
            ""
          );
        })}
      </ul>
    </div>
  );
};

const mapStateToProps = (state) => ({
  currentFavouritesList: state.container.currentFavouritesList,
});

// mapping action and store the function via props
export default connect(mapStateToProps)(SidebarContent);
