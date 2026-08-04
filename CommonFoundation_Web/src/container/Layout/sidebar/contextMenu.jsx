import React, { useEffect, useCallback } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { containerActions } from "../../../redux/actions";

const ContextMenu = (props) => {
  const { t } = useTranslation("common");

  const { dropDown, setDropdown, dropdownPosition, showRemoveLink } = props;

  const handleClick = useCallback(
    () => (dropDown ? setDropdown(false) : null),
    //eslint-disable-next-line
    [dropDown]
  );

  useEffect(() => {
    document.addEventListener("click", handleClick);
    document.addEventListener("scroll", handleClick);

    return () => {
      document.removeEventListener("click", handleClick);
      document.removeEventListener("scroll", handleClick);
    };
  });

  useEffect(() => {
    props.setCurrentFavouritesList(props.addToFavouritesListFromServer);
    //eslint-disable-next-line
  }, [props.addToFavouritesListFromServer]);

  const AddToFavouritesList = () => {
    let copyList = [...props.currentFavouritesList];
    if (props.selectedScreen) {
      copyList = [...copyList, props.selectedScreen];
      props.saveScreenInFavouritesList(props.userId, props.selectedScreen);
    }
    const uniqueList = [...new Set(copyList)];
    props.setCurrentFavouritesList(uniqueList);
  };

  const RemoveFromFavouritesList = () => {
    if (props.selectedScreen) {
      const remainingData = [...props.currentFavouritesList].filter(
        (x) => x !== props.selectedScreen
      );
      props.setCurrentFavouritesList(remainingData);
      props.removeScreenFromFavouritesList(props.userId, props.selectedScreen);
    }
  };

  return (
    <div
      className={
        dropDown ? "context-menu-class show " : "context-menu-class hide"
      }
      style={{ top: dropdownPosition.yPos, left: dropdownPosition.xPos }}
    >
      <div className="topbar__collapse topbar__collapse--language dropdown-alignment white-background">
        <div className="nav-dropdown">
          {showRemoveLink ? (
            <div
              className="topbar__language-btn  nav-dropdown-button cursor_pointer"
              onClick={() => {
                RemoveFromFavouritesList();
                setDropdown(false);
              }}
            >
              {t("remove_favourites")}
            </div>
          ) : (
            <div
              className="topbar__language-btn  nav-dropdown-button cursor_pointer"
              onClick={() => {
                AddToFavouritesList();
                setDropdown(false);
              }}
            >
              {t("add_favorites")}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

const mapStateToProps = (state) => ({
  userId: state.authentication.userId,
  currentFavouritesList: state.container.currentFavouritesList,
  selectedScreen: state.container.selectedScreen,
  addToFavouritesListFromServer: state.authentication.screenPreferences,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setCurrentFavouritesList: (data) =>
    dispatch(containerActions.setCurrentFavouritesList(data)),
  saveScreenInFavouritesList: (userId, screenId) =>
    dispatch(containerActions.saveScreenInFavouritesList(userId, screenId)),
  removeScreenFromFavouritesList: (userId, screenId) =>
    dispatch(containerActions.removeScreenFromFavouritesList(userId, screenId)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(ContextMenu);
