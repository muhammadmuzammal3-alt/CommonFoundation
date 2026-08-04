import React, { useEffect } from "react";
import { Button } from "reactstrap";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { systemActions } from "../../../redux/actions";
import DragableModal from "../DragableModal/DragableModal";
// eslint-disable-next-line no-unused-vars

let columnPreferences = [];

const ChangeViewModal = (props) => {
  const { t } = useTranslation("common");

  const updateCurrentVisibility = (e) => {
    // Update the Preference array on each checked and unchecked

    const options = [...columnPreferences];
    let index;

    if (e.target.checked) {
      index = options.indexOf(e.target.value);
      if (index === -1) {
        options.push(e.target.value);
      }
    } else {
      index = options.indexOf(e.target.value);
      if (index !== -1) {
        options.splice(index, 1);
      }
    }

    columnPreferences = options;
  };

  const setScreenPereference = () => {
    props.setColumnPreferences(columnPreferences); // To save the preference to server
    props.setScreenColumnPreferences(columnPreferences); // To update the redux
    props.changeViewToggle(); // Close the change view modal
  };

  useEffect(() => {
    columnPreferences = props.columnNames;
    // eslint-disable-next-line
  }, [props.columnNames, props.changeViewModal]);

  return (
    <React.Fragment>
      <DragableModal
        size="md"
        modal={props.changeViewModal}
        toggle={props.changeViewToggle}
        headerTitle={t("change_view")}
      >
        <div className="modal-height-changeView scrollable">
          {props.columnHeaders.map((item) => {
            const value = columnPreferences.includes(item.id);
            return (
              <div key={item.id} className="dragHandle-setting">
                <input
                  type="checkbox"
                  value={item.id}
                  defaultChecked={value}
                  onChange={(event) => {
                    updateCurrentVisibility(event);
                  }}
                />
                {"   "}
                <span>{t(item.Header)}</span>
              </div>
            );
          })}
        </div>
        <hr />
        <Button
          type="button"
          color="success"
          className="submit-button"
          onClick={() => {
            setScreenPereference();
          }}
        >
          {t("submit")}
        </Button>
      </DragableModal>
    </React.Fragment>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  columnNames: state.system.screenColumnPreferences,
  columnHeaders: state.system.screenColumnHeaders,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setScreenColumnPreferences: (data) =>
    dispatch(systemActions.setScreenColumnPreferences(data)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(ChangeViewModal);
